using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using WebResourceManagerStudio.Models;

namespace WebResourceManagerStudio.Services
{
    public class WebResourceDataService
    {
        private readonly IOrganizationService _service;

        public WebResourceDataService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<SolutionItem> RetrieveSolutions()
        {
            var qe = new QueryExpression("solution")
            {
                ColumnSet = new ColumnSet("solutionid", "uniquename", "friendlyname", "version", "ismanaged", "publisherid"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("isvisible", ConditionOperator.Equal, true);
            qe.AddOrder("friendlyname", OrderType.Ascending);

            // Link to publisher to get prefix
            var linkPub = qe.AddLink("publisher", "publisherid", "publisherid", JoinOperator.LeftOuter);
            linkPub.Columns = new ColumnSet("customizationprefix");
            linkPub.EntityAlias = "pub";

            var resp = _service.RetrieveMultiple(qe);
            var list = new List<SolutionItem>();

            foreach (var ent in resp.Entities)
            {
                string prefix = string.Empty;
                if (ent.Contains("pub.customizationprefix"))
                {
                    prefix = ent.GetAttributeValue<AliasedValue>("pub.customizationprefix")?.Value?.ToString() ?? string.Empty;
                }

                list.Add(new SolutionItem
                {
                    SolutionId = ent.Id,
                    UniqueName = ent.GetAttributeValue<string>("uniquename") ?? string.Empty,
                    FriendlyName = ent.GetAttributeValue<string>("friendlyname") ?? ent.GetAttributeValue<string>("uniquename") ?? "Solution",
                    Version = ent.GetAttributeValue<string>("version") ?? "1.0.0.0",
                    IsManaged = ent.GetAttributeValue<bool>("ismanaged"),
                    Prefix = prefix
                });
            }

            return list;
        }

        public List<WebResourceItem> RetrieveWebResources(Guid? solutionId = null, bool unmanagedOnly = false, Action<int, string>? progress = null)
        {
            progress?.Invoke(20, "Querying web resource records...");

            HashSet<Guid>? solutionWebResourceIds = null;
            if (solutionId.HasValue && solutionId.Value != Guid.Empty)
            {
                // ComponentType 61 = WebResource
                solutionWebResourceIds = new HashSet<Guid>();
                var scQe = new QueryExpression("solutioncomponent")
                {
                    ColumnSet = new ColumnSet("objectid"),
                    Criteria = new FilterExpression(LogicalOperator.And),
                    PageInfo = new PagingInfo { PageNumber = 1, Count = 5000 }
                };
                scQe.Criteria.AddCondition("solutionid", ConditionOperator.Equal, solutionId.Value);
                scQe.Criteria.AddCondition("componenttype", ConditionOperator.Equal, 61);

                while (true)
                {
                    var scResp = _service.RetrieveMultiple(scQe);
                    foreach (var sc in scResp.Entities)
                    {
                        var objId = sc.GetAttributeValue<Guid>("objectid");
                        if (objId != Guid.Empty) solutionWebResourceIds.Add(objId);
                    }
                    if (!scResp.MoreRecords) break;
                    scQe.PageInfo.PageNumber++;
                    scQe.PageInfo.PagingCookie = scResp.PagingCookie;
                }
            }

            // Retrieve Web Resources
            var qe = new QueryExpression("webresource")
            {
                ColumnSet = new ColumnSet("webresourceid", "name", "displayname", "description", "webresourcetype", "ismanaged", "iscustomizable", "modifiedon", "modifiedby"),
                Criteria = new FilterExpression(LogicalOperator.And),
                PageInfo = new PagingInfo { PageNumber = 1, Count = 5000 }
            };

            if (unmanagedOnly)
            {
                qe.Criteria.AddCondition("ismanaged", ConditionOperator.Equal, false);
            }

            var results = new List<WebResourceItem>();
            int page = 1;

            while (true)
            {
                progress?.Invoke(Math.Min(80, 20 + page * 10), $"Retrieving web resource records (page {page})...");
                var resp = _service.RetrieveMultiple(qe);

                foreach (var ent in resp.Entities)
                {
                    if (solutionWebResourceIds != null && !solutionWebResourceIds.Contains(ent.Id))
                    {
                        continue;
                    }

                    int typeCode = ent.Contains("webresourcetype") && ent["webresourcetype"] is OptionSetValue osv ? osv.Value : 0;
                    var modBy = ent.GetAttributeValue<EntityReference>("modifiedby");

                    results.Add(new WebResourceItem
                    {
                        Id = ent.Id,
                        Name = ent.GetAttributeValue<string>("name") ?? string.Empty,
                        DisplayName = ent.GetAttributeValue<string>("displayname") ?? string.Empty,
                        Description = ent.GetAttributeValue<string>("description") ?? string.Empty,
                        TypeCode = typeCode,
                        IsManaged = ent.GetAttributeValue<bool>("ismanaged"),
                        IsCustomizable = ent.Contains("iscustomizable") ? ent.GetAttributeValue<BooleanManagedProperty>("iscustomizable").Value : true,
                        ModifiedOn = ent.GetAttributeValue<DateTime?>("modifiedon"),
                        ModifiedByName = modBy?.Name ?? string.Empty
                    });
                }

                if (!resp.MoreRecords) break;
                qe.PageInfo.PageNumber++;
                qe.PageInfo.PagingCookie = resp.PagingCookie;
                page++;
            }

            progress?.Invoke(90, $"Loaded {results.Count} web resources.");
            return results.OrderBy(r => r.Name).ToList();
        }

        public string RetrieveWebResourceContent(Guid webResourceId)
        {
            var ent = _service.Retrieve("webresource", webResourceId, new ColumnSet("content", "webresourcetype"));
            return ent.GetAttributeValue<string>("content") ?? string.Empty;
        }

        public void SaveWebResourceContent(Guid webResourceId, string base64Content)
        {
            var ent = new Entity("webresource", webResourceId);
            ent["content"] = base64Content;
            _service.Update(ent);
        }

        public void PublishWebResource(Guid webResourceId)
        {
            var req = new PublishXmlRequest
            {
                ParameterXml = $"<importexportxml><webresources><webresource>{webResourceId}</webresource></webresources></importexportxml>"
            };
            _service.Execute(req);
        }

        public void PublishAll(IEnumerable<Guid> webResourceIds)
        {
            var ids = webResourceIds.Distinct().ToList();
            if (ids.Count == 0) return;

            var sb = new System.Text.StringBuilder();
            sb.Append("<importexportxml><webresources>");
            foreach (var id in ids)
            {
                sb.Append($"<webresource>{id}</webresource>");
            }
            sb.Append("</webresources></importexportxml>");

            var req = new PublishXmlRequest { ParameterXml = sb.ToString() };
            _service.Execute(req);
        }

        public Guid CreateWebResource(string name, string displayName, string description, int typeCode, string base64Content, string? solutionUniqueName = null)
        {
            var ent = new Entity("webresource");
            ent["name"] = name;
            ent["displayname"] = displayName;
            ent["description"] = description;
            ent["webresourcetype"] = new OptionSetValue(typeCode);
            ent["content"] = base64Content;

            Guid id = _service.Create(ent);

            // Link to solution if specified
            if (!string.IsNullOrEmpty(solutionUniqueName) && !solutionUniqueName.Equals("Default", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var addReq = new AddSolutionComponentRequest
                    {
                        ComponentId = id,
                        ComponentType = 61, // WebResource
                        SolutionUniqueName = solutionUniqueName,
                        AddRequiredComponents = false
                    };
                    _service.Execute(addReq);
                }
                catch
                {
                    // Fallback: created in environment default
                }
            }

            return id;
        }

        public void DeleteWebResource(Guid webResourceId)
        {
            _service.Delete("webresource", webResourceId);
        }
    }
}
