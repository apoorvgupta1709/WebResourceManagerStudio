using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using WebResourceManagerStudio.Models;

namespace WebResourceManagerStudio.Services
{
    public class WebResourceCodingAssistService
    {
        private readonly List<CodeSnippetItem> _snippets = new List<CodeSnippetItem>();

        public WebResourceCodingAssistService()
        {
            InitializeSnippets();
        }

        public IReadOnlyList<CodeSnippetItem> Snippets => _snippets;

        public List<string> GetCategories()
        {
            var cats = new List<string> { "All Categories" };
            cats.AddRange(_snippets.Select(s => s.Category).Distinct().OrderBy(c => c));
            return cats;
        }

        public List<CodeSnippetItem> FilterSnippets(string category, string searchTerm)
        {
            var query = _snippets.AsEnumerable();

            if (!string.IsNullOrEmpty(category) && !category.Equals("All Categories", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(s => s.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim();
                query = query.Where(s => s.Title.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         s.Description.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         s.Tags.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         s.Code.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query.ToList();
        }

        public string ModernizeLegacyXrmPage(string originalCode, out int replacementsCount)
        {
            replacementsCount = 0;
            if (string.IsNullOrEmpty(originalCode)) return originalCode;

            string modernized = originalCode;

            // Count occurrences of Xrm.Page
            var matches = Regex.Matches(modernized, @"\bXrm\.Page\b");
            replacementsCount = matches.Count;

            if (replacementsCount == 0) return originalCode;

            // Replace Xrm.Page with formContext
            modernized = Regex.Replace(modernized, @"\bXrm\.Page\b", "formContext");

            // Ensure formContext declaration is present in function signatures
            if (!modernized.Contains("getFormContext()"))
            {
                var sb = new StringBuilder();
                sb.AppendLine("// [Modernized by WebResource Manager Studio]");
                sb.AppendLine("// Ensure executionContext is passed as the first parameter in Form Event Handlers");
                sb.AppendLine("function initFormContext(executionContext) {");
                sb.AppendLine("    const formContext = executionContext.getFormContext();");
                sb.AppendLine("    return formContext;");
                sb.AppendLine("}");
                sb.AppendLine();
                sb.Append(modernized);
                modernized = sb.ToString();
            }

            return modernized;
        }

        public string WrapWithTryCatch(string code, string functionName = "executeAction")
        {
            if (string.IsNullOrWhiteSpace(code)) return code;

            var sb = new StringBuilder();
            sb.AppendLine("try {");
            string[] lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            foreach (var line in lines)
            {
                sb.AppendLine("    " + line);
            }
            sb.AppendLine("} catch (error) {");
            sb.AppendLine($"    console.error(\"Error in {functionName}:\", error);");
            sb.AppendLine("    if (typeof Xrm !== \"undefined\" && Xrm.Navigation && Xrm.Navigation.openAlertDialog) {");
            sb.AppendLine("        Xrm.Navigation.openAlertDialog({");
            sb.AppendLine("            text: \"An unexpected error occurred: \" + (error.message || error),");
            sb.AppendLine($"            title: \"Script Error ({functionName})\"");
            sb.AppendLine("        });");
            sb.AppendLine("    } else {");
            sb.AppendLine("        alert(\"Error: \" + (error.message || error));");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            return sb.ToString();
        }

        public string GenerateWebApiCall(string operation, string tableLogicalName, string selectFields, string filterCondition)
        {
            if (string.IsNullOrWhiteSpace(tableLogicalName)) tableLogicalName = "account";
            tableLogicalName = tableLogicalName.Trim().ToLowerInvariant();

            string cleanFields = string.IsNullOrWhiteSpace(selectFields) ? "name" : selectFields.Trim();
            string cleanFilter = string.IsNullOrWhiteSpace(filterCondition) ? "statecode eq 0" : filterCondition.Trim();

            var sb = new StringBuilder();

            switch (operation.ToLowerInvariant())
            {
                case "retrieverecord":
                    sb.AppendLine($"/**");
                    sb.AppendLine($" * Retrieve a single {tableLogicalName} record");
                    sb.AppendLine($" * @param {{string}} recordId - GUID of {tableLogicalName}");
                    sb.AppendLine($" */");
                    sb.AppendLine($"async function retrieve{ToPascalCase(tableLogicalName)}(recordId) {{");
                    sb.AppendLine($"    try {{");
                    sb.AppendLine($"        Xrm.Utility.showProgressIndicator(\"Loading {tableLogicalName} details...\");");
                    sb.AppendLine($"        const options = \"?$select={cleanFields}\";");
                    sb.AppendLine($"        const result = await Xrm.WebApi.online.retrieveRecord(\"{tableLogicalName}\", recordId, options);");
                    sb.AppendLine($"        console.log(\"Retrieved {tableLogicalName}:\", result);");
                    sb.AppendLine($"        return result;");
                    sb.AppendLine($"    }} catch (error) {{");
                    sb.AppendLine($"        console.error(\"Failed to retrieve {tableLogicalName}:\", error);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: error.message, title: \"Retrieve Error\" }});");
                    sb.AppendLine($"    }} finally {{");
                    sb.AppendLine($"        Xrm.Utility.closeProgressIndicator();");
                    sb.AppendLine($"    }}");
                    sb.AppendLine($"}}");
                    break;

                case "retrievemultiple":
                case "retrievemultiplerecords":
                    sb.AppendLine($"/**");
                    sb.AppendLine($" * Retrieve multiple {tableLogicalName} records matching filter");
                    sb.AppendLine($" */");
                    sb.AppendLine($"async function query{ToPascalCase(tableLogicalName)}Records() {{");
                    sb.AppendLine($"    try {{");
                    sb.AppendLine($"        Xrm.Utility.showProgressIndicator(\"Querying {tableLogicalName} records...\");");
                    sb.AppendLine($"        const options = \"?$select={cleanFields}&$filter={cleanFilter}&$top=50\";");
                    sb.AppendLine($"        const response = await Xrm.WebApi.online.retrieveMultipleRecords(\"{tableLogicalName}\", options);");
                    sb.AppendLine($"        console.log(`Found ${{response.entities.length}} {tableLogicalName} records:`, response.entities);");
                    sb.AppendLine($"        return response.entities;");
                    sb.AppendLine($"    }} catch (error) {{");
                    sb.AppendLine($"        console.error(\"Query error for {tableLogicalName}:\", error);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: error.message, title: \"Query Error\" }});");
                    sb.AppendLine($"    }} finally {{");
                    sb.AppendLine($"        Xrm.Utility.closeProgressIndicator();");
                    sb.AppendLine($"    }}");
                    sb.AppendLine($"}}");
                    break;

                case "createrecord":
                    sb.AppendLine($"/**");
                    sb.AppendLine($" * Create a new {tableLogicalName} record");
                    sb.AppendLine($" * @param {{object}} data - Attributes payload");
                    sb.AppendLine($" */");
                    sb.AppendLine($"async function create{ToPascalCase(tableLogicalName)}(data) {{");
                    sb.AppendLine($"    try {{");
                    sb.AppendLine($"        Xrm.Utility.showProgressIndicator(\"Creating new {tableLogicalName}...\");");
                    sb.AppendLine($"        const payload = data || {{");
                    sb.AppendLine($"            name: \"Sample {ToPascalCase(tableLogicalName)}\"");
                    sb.AppendLine($"        }};");
                    sb.AppendLine($"        const response = await Xrm.WebApi.online.createRecord(\"{tableLogicalName}\", payload);");
                    sb.AppendLine($"        console.log(\"Created {tableLogicalName} with ID:\", response.id);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: \"Created successfully with ID: \" + response.id, title: \"Success\" }});");
                    sb.AppendLine($"        return response.id;");
                    sb.AppendLine($"    }} catch (error) {{");
                    sb.AppendLine($"        console.error(\"Failed to create {tableLogicalName}:\", error);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: error.message, title: \"Creation Error\" }});");
                    sb.AppendLine($"    }} finally {{");
                    sb.AppendLine($"        Xrm.Utility.closeProgressIndicator();");
                    sb.AppendLine($"    }}");
                    sb.AppendLine($"}}");
                    break;

                case "updaterecord":
                    sb.AppendLine($"/**");
                    sb.AppendLine($" * Update an existing {tableLogicalName} record");
                    sb.AppendLine($" * @param {{string}} recordId - GUID of {tableLogicalName}");
                    sb.AppendLine($" * @param {{object}} updateData - Changed attributes payload");
                    sb.AppendLine($" */");
                    sb.AppendLine($"async function update{ToPascalCase(tableLogicalName)}(recordId, updateData) {{");
                    sb.AppendLine($"    try {{");
                    sb.AppendLine($"        Xrm.Utility.showProgressIndicator(\"Updating {tableLogicalName}...\");");
                    sb.AppendLine($"        const payload = updateData || {{");
                    sb.AppendLine($"            description: \"Updated via WebResource script at \" + new Date().toISOString()");
                    sb.AppendLine($"        }};");
                    sb.AppendLine($"        const response = await Xrm.WebApi.online.updateRecord(\"{tableLogicalName}\", recordId, payload);");
                    sb.AppendLine($"        console.log(\"Updated {tableLogicalName} ID:\", response.id);");
                    sb.AppendLine($"        return response.id;");
                    sb.AppendLine($"    }} catch (error) {{");
                    sb.AppendLine($"        console.error(\"Failed to update {tableLogicalName}:\", error);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: error.message, title: \"Update Error\" }});");
                    sb.AppendLine($"    }} finally {{");
                    sb.AppendLine($"        Xrm.Utility.closeProgressIndicator();");
                    sb.AppendLine($"    }}");
                    sb.AppendLine($"}}");
                    break;

                case "deleterecord":
                    sb.AppendLine($"/**");
                    sb.AppendLine($" * Delete a {tableLogicalName} record with confirmation");
                    sb.AppendLine($" * @param {{string}} recordId - GUID of {tableLogicalName}");
                    sb.AppendLine($" */");
                    sb.AppendLine($"async function delete{ToPascalCase(tableLogicalName)}(recordId) {{");
                    sb.AppendLine($"    try {{");
                    sb.AppendLine($"        const confirmDialog = {{ text: \"Are you sure you want to delete this {tableLogicalName}?\", title: \"Confirm Delete\" }};");
                    sb.AppendLine($"        const response = await Xrm.Navigation.openConfirmDialog(confirmDialog);");
                    sb.AppendLine($"        if (!response.confirmed) return false;");
                    sb.AppendLine();
                    sb.AppendLine($"        Xrm.Utility.showProgressIndicator(\"Deleting {tableLogicalName}...\");");
                    sb.AppendLine($"        const result = await Xrm.WebApi.online.deleteRecord(\"{tableLogicalName}\", recordId);");
                    sb.AppendLine($"        console.log(\"Deleted {tableLogicalName} ID:\", result.id);");
                    sb.AppendLine($"        return true;");
                    sb.AppendLine($"    }} catch (error) {{");
                    sb.AppendLine($"        console.error(\"Delete error for {tableLogicalName}:\", error);");
                    sb.AppendLine($"        Xrm.Navigation.openAlertDialog({{ text: error.message, title: \"Delete Error\" }});");
                    sb.AppendLine($"        return false;");
                    sb.AppendLine($"    }} finally {{");
                    sb.AppendLine($"        Xrm.Utility.closeProgressIndicator();");
                    sb.AppendLine($"    }}");
                    sb.AppendLine($"}}");
                    break;

                default:
                    sb.AppendLine($"// Web API Operation: {operation} on {tableLogicalName}");
                    sb.AppendLine($"const result = await Xrm.WebApi.online.retrieveRecord(\"{tableLogicalName}\", id, \"?$select={cleanFields}\");");
                    break;
            }

            return sb.ToString();
        }

        private static string ToPascalCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            var parts = input.Split(new[] { '_', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var sb = new StringBuilder();
            foreach (var p in parts)
            {
                if (p.Length > 0)
                {
                    sb.Append(char.ToUpperInvariant(p[0]));
                    if (p.Length > 1) sb.Append(p.Substring(1).ToLowerInvariant());
                }
            }
            return sb.ToString();
        }

        private void InitializeSnippets()
        {
            // 1. FORM EVENTS & LIFECYCLE
            _snippets.Add(new CodeSnippetItem
            {
                Id = "form_onload",
                Title = "Form OnLoad Handler (Modern Standard)",
                Category = "Form Events & Lifecycle",
                Description = "Production-ready Form OnLoad event handler with executionContext, formContext initialization, and clean execution.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/events/form-onload",
                Tags = "onload, form, executioncontext, formcontext, lifecycle",
                Code = @"/**
 * Form OnLoad Event Handler
 * @param {XrmClientApi.EventContext} executionContext - Standard Dataverse execution context
 */
function onFormLoad(executionContext) {
    if (!executionContext) {
        console.error(""Missing executionContext. Ensure 'Pass execution context as first parameter' is checked in form properties."");
        return;
    }

    const formContext = executionContext.getFormContext();
    const formType = formContext.ui.getFormType(); // 1: Create, 2: Update, 3: Read Only, 4: Disabled

    console.log(`[Form OnLoad] Initialized on ${formContext.data.entity.getEntityName()} form type: ${formType}`);

    try {
        if (formType === 1) {
            // Form is in Create Mode
            initializeDefaultValues(formContext);
        } else if (formType === 2) {
            // Form is in Update Mode
            applyFormSecurityRules(formContext);
        }
    } catch (error) {
        console.error(""Error in onFormLoad:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Form Initialization Error"" });
    }
}

function initializeDefaultValues(formContext) {
    // Set default initial values here
}

function applyFormSecurityRules(formContext) {
    // Lock or unlock fields based on record status
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "field_onchange",
                Title = "Field OnChange Handler with Dirty Check",
                Category = "Form Events & Lifecycle",
                Description = "Field OnChange handler that inspects old/new value, checks if the attribute is dirty, and updates dependent controls.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/events/attribute-onchange",
                Tags = "onchange, field, attribute, dirty, validation",
                Code = @"/**
 * Field OnChange Event Handler
 * @param {XrmClientApi.EventContext} executionContext - Dataverse execution context
 */
function onFieldChange(executionContext) {
    if (!executionContext) return;
    const formContext = executionContext.getFormContext();

    // Get the source attribute triggering this event
    const attribute = executionContext.getEventSource();
    const attributeName = attribute.getName();
    const currentValue = attribute.getValue();
    const isDirty = attribute.getIsDirty();

    console.log(`[Field OnChange] ${attributeName} changed to:`, currentValue, `(isDirty: ${isDirty})`);

    if (currentValue === null || currentValue === undefined) {
        // Handle clear / empty state
        return;
    }

    // Example: Dynamically require or unlock a dependent field
    const dependentControl = formContext.getControl(""description"");
    if (dependentControl) {
        formContext.getAttribute(""description"").setRequiredLevel(currentValue ? ""required"" : ""none"");
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "form_onsave",
                Title = "Form OnSave Handler with preventDefault Validation",
                Category = "Form Events & Lifecycle",
                Description = "Form OnSave handler with validation and executionContext.getEventArgs().preventDefault() to cancel invalid saves.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/events/form-onsave",
                Tags = "onsave, preventdefault, validation, savemode",
                Code = @"/**
 * Form OnSave Event Handler
 * @param {XrmClientApi.SaveEventContext} executionContext - Save execution context
 */
function onFormSave(executionContext) {
    if (!executionContext) return;
    const formContext = executionContext.getFormContext();
    const saveEventArgs = executionContext.getEventArgs();
    const saveMode = saveEventArgs.getSaveMode(); // 1: Save, 2: Save and Close, 59: AutoSave, 70: AutoSave on navigate

    // Ignore autosave if desired:
    // if (saveMode === 70 || saveMode === 59) return;

    // Run business validation
    const targetAttribute = formContext.getAttribute(""telephone1"");
    const phoneValue = targetAttribute ? targetAttribute.getValue() : null;

    if (!phoneValue) {
        // Prevent form save and show validation message
        saveEventArgs.preventDefault();

        formContext.ui.setFormNotification(""Please provide a valid phone number before saving."", ""ERROR"", ""VALIDATION_PHONE"");
        if (targetAttribute) {
            formContext.getControl(""telephone1"").setFocus();
        }
    } else {
        // Clear any previous error notification
        formContext.ui.clearFormNotification(""VALIDATION_PHONE"");
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "ribbon_enable_rule",
                Title = "Ribbon / Command Bar Rule (Enable or Action)",
                Category = "Form Events & Lifecycle",
                Description = "Standard ribbon command button action or enable rule receiving PrimaryControl / SelectedControlSelectedItemIds.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/customize-commands-ribbon",
                Tags = "ribbon, commandbar, enable rule, button, primarycontrol",
                Code = @"/**
 * Ribbon / Command Bar Custom Action
 * @param {object} primaryControl - Passed as CRM Parameter 'PrimaryControl'
 * @param {Array<string>} selectedItemIds - Passed as CRM Parameter 'SelectedControlSelectedItemIds'
 */
function onCustomRibbonButtonClick(primaryControl, selectedItemIds) {
    // primaryControl can be formContext (on a form) or gridControl (on a view/subgrid)
    const formContext = primaryControl;

    if (selectedItemIds && selectedItemIds.length > 0) {
        console.log(`Ribbon button clicked on subgrid with ${selectedItemIds.length} items selected:`, selectedItemIds);
        Xrm.Navigation.openAlertDialog({
            text: `Selected ${selectedItemIds.length} records for batch processing.`,
            title: ""Batch Action""
        });
        return;
    }

    if (formContext && formContext.data && formContext.data.entity) {
        const entityId = formContext.data.entity.getId();
        const entityName = formContext.data.entity.getEntityName();
        console.log(`Ribbon button clicked on ${entityName} record: ${entityId}`);

        Xrm.Navigation.openConfirmDialog({
            text: ""Do you wish to execute this custom action on the active record?"",
            title: ""Confirm Action""
        }).then(response => {
            if (response.confirmed) {
                // Execute logic
            }
        });
    }
}

/**
 * Ribbon Button Enable Rule
 * @param {object} primaryControl - CRM Parameter 'PrimaryControl'
 * @returns {boolean} Whether button is enabled
 */
function isCustomButtonEnabled(primaryControl) {
    if (!primaryControl || !primaryControl.data) return true;
    const formType = primaryControl.ui.getFormType();
    // Disable on create mode
    return formType !== 1;
}"
            });

            // 2. DATAVERSE WEB API (CRUD & QUERIES)
            _snippets.Add(new CodeSnippetItem
            {
                Id = "webapi_retrieve_record",
                Title = "Xrm.WebApi.retrieveRecord (Single Record Async)",
                Category = "Dataverse Web API (CRUD & Queries)",
                Description = "Async retrieve of a specific record by ID with $select columns and $expand lookup joins.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi/retrieverecord",
                Tags = "webapi, retrieve, record, get, async",
                Code = @"/**
 * Retrieve specific record attributes using modern async/await
 * @param {string} entityLogicalName - e.g. 'account'
 * @param {string} recordId - GUID of target record
 */
async function fetchRecordDetails(entityLogicalName, recordId) {
    try {
        Xrm.Utility.showProgressIndicator(""Retrieving record..."");
        const options = ""?$select=name,telephone1,revenue,createdon&$expand=primarycontactid($select=fullname,emailaddress1)"";
        
        const record = await Xrm.WebApi.online.retrieveRecord(entityLogicalName, recordId, options);
        console.log(""Retrieved record successfully:"", record);

        // Access expanded lookup properties
        if (record.primarycontactid) {
            console.log(""Primary Contact:"", record.primarycontactid.fullname, record.primarycontactid.emailaddress1);
        }

        return record;
    } catch (error) {
        console.error(""Error retrieving record:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Retrieve Failed"" });
        return null;
    } finally {
        Xrm.Utility.closeProgressIndicator();
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "webapi_retrieve_multiple",
                Title = "Xrm.WebApi.retrieveMultipleRecords (OData Query / FetchXml)",
                Category = "Dataverse Web API (CRUD & Queries)",
                Description = "Query multiple records with OData filter, ordering, top count, or custom FetchXML.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi/retrievemultiplerecords",
                Tags = "webapi, query, retrievemultiple, filter, fetchxml",
                Code = @"/**
 * Query multiple records with OData $filter and $select
 */
async function queryActiveAccounts() {
    try {
        Xrm.Utility.showProgressIndicator(""Querying Dataverse records..."");
        const options = ""?$select=accountid,name,address1_city,revenue&$filter=statecode eq 0 and revenue gt 50000&$orderby=name asc&$top=25"";

        const response = await Xrm.WebApi.online.retrieveMultipleRecords(""account"", options);
        console.log(`Found ${response.entities.length} records:`, response.entities);

        response.entities.forEach(account => {
            console.log(`- ${account.name} (Revenue: ${account.revenue}, City: ${account.address1_city})`);
        });

        return response.entities;
    } catch (error) {
        console.error(""Query execution failed:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Query Error"" });
        return [];
    } finally {
        Xrm.Utility.closeProgressIndicator();
    }
}

/**
 * Alternative: Query using encoded FetchXML
 */
async function queryWithFetchXml(fetchXmlString) {
    const encodedFetch = encodeURIComponent(fetchXmlString);
    const response = await Xrm.WebApi.online.retrieveMultipleRecords(""contact"", `?fetchXml=${encodedFetch}`);
    return response.entities;
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "webapi_create_record",
                Title = "Xrm.WebApi.createRecord (With Lookups & Optionsets)",
                Category = "Dataverse Web API (CRUD & Queries)",
                Description = "Creates a record in Dataverse including single-valued navigation properties (lookups) via @odata.bind.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi/createrecord",
                Tags = "webapi, create, lookup, odata.bind, insert",
                Code = @"/**
 * Create a new record with lookups and standard fields
 * @param {string} parentAccountId - GUID of parent account for lookup bind
 */
async function createNewContact(parentAccountId) {
    try {
        Xrm.Utility.showProgressIndicator(""Creating new contact..."");

        const newContact = {
            firstname: ""Jane"",
            lastname: ""Doe"",
            emailaddress1: ""jane.doe@example.com"",
            gendercode: 2, // Choice / Optionset value
            // Bind lookup using plural navigation entity set name:
            ""parentcustomerid_account@odata.bind"": `/accounts(${parentAccountId.replace(/[{}]/g, """")})`
        };

        const result = await Xrm.WebApi.online.createRecord(""contact"", newContact);
        console.log(""Contact created with ID:"", result.id);

        Xrm.Navigation.openAlertDialog({
            text: `Contact successfully created with ID: ${result.id}`,
            title: ""Record Created""
        });

        return result.id;
    } catch (error) {
        console.error(""Failed to create contact:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Create Error"" });
        return null;
    } finally {
        Xrm.Utility.closeProgressIndicator();
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "webapi_update_record",
                Title = "Xrm.WebApi.updateRecord (Update Attributes & Clear Lookups)",
                Category = "Dataverse Web API (CRUD & Queries)",
                Description = "Updates an existing record by ID, changes attributes, or disassociates lookups.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi/updaterecord",
                Tags = "webapi, update, patch, lookup, clear",
                Code = @"/**
 * Update attributes on an existing record
 * @param {string} recordId - Target record GUID
 */
async function updateAccountDetails(recordId) {
    try {
        Xrm.Utility.showProgressIndicator(""Saving updates..."");

        const updatePayload = {
            telephone1: ""+1-555-0199"",
            description: ""Updated automatically via WebResource Studio at "" + new Date().toLocaleString(),
            donotemail: true
            // To clear a lookup reference, set its navigation property to null:
            // ""primarycontactid@odata.bind"": null
        };

        const result = await Xrm.WebApi.online.updateRecord(""account"", recordId.replace(/[{}]/g, """"), updatePayload);
        console.log(""Record updated successfully. ID:"", result.id);
        return result.id;
    } catch (error) {
        console.error(""Update failed:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Update Error"" });
        return null;
    } finally {
        Xrm.Utility.closeProgressIndicator();
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "webapi_execute_action",
                Title = "Xrm.WebApi.online.execute (Custom API / Action Call)",
                Category = "Dataverse Web API (CRUD & Queries)",
                Description = "Calls a Dataverse Custom API or unbound/bound Custom Process Action using Xrm.WebApi.online.execute.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi/online/execute",
                Tags = "webapi, execute, customapi, action, bound, unbound",
                Code = @"/**
 * Execute a Custom API or Unbound Action in Dataverse
 */
async function callDataverseCustomApi(inputParameterValue) {
    try {
        Xrm.Utility.showProgressIndicator(""Executing custom API..."");

        // Define the request structure for your Custom API
        const request = {
            // Logical name of the custom action or Custom API unique name:
            operationName: ""new_CalculateRiskScore"", 
            operationType: 0, // 0: Action, 1: Function, 2: CRUD
            
            // Parameters expected by the Custom API
            InputParam1: inputParameterValue,
            IncludeHistoricalData: true,

            getMetadata: function () {
                return {
                    boundParameter: null, // null for unbound action
                    parameterTypes: {
                        InputParam1: { typeName: ""Edm.String"", structuralProperty: 1 },
                        IncludeHistoricalData: { typeName: ""Edm.Boolean"", structuralProperty: 1 }
                    },
                    operationType: 0,
                    operationName: ""new_CalculateRiskScore""
                };
            }
        };

        const rawResponse = await Xrm.WebApi.online.execute(request);
        const jsonResponse = await rawResponse.json();
        console.log(""Custom API Output:"", jsonResponse);
        return jsonResponse;
    } catch (error) {
        console.error(""Custom API execution failed:"", error);
        Xrm.Navigation.openAlertDialog({ text: error.message, title: ""Action Error"" });
    } finally {
        Xrm.Utility.closeProgressIndicator();
    }
}"
            });

            // 3. FORM FIELDS & CONTROL MANIPULATION
            _snippets.Add(new CodeSnippetItem
            {
                Id = "field_visibility_disabled",
                Title = "Field Visibility, Requirement & Disabled States",
                Category = "Form Fields & Control Manipulation",
                Description = "Standard methods to show/hide, enable/disable, and set required level for form attributes.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/controls/setvisible",
                Tags = "setvisible, setdisabled, setrequiredlevel, control, attribute",
                Code = @"/**
 * Manipulate visibility, lock state and requirement of form controls
 * @param {XrmClientApi.FormContext} formContext
 */
function setControlStates(formContext) {
    const attribute = formContext.getAttribute(""creditlimit"");
    const control = formContext.getControl(""creditlimit"");

    if (attribute && control) {
        // Set Required Level: 'none' | 'required' | 'recommended'
        attribute.setRequiredLevel(""required"");

        // Enable / Disable (Lock / Unlock) field
        control.setDisabled(false);

        // Show / Hide control
        control.setVisible(true);

        // Set Focus
        control.setFocus();
    }

    // Toggle entire Tab or Section visibility:
    const generalTab = formContext.ui.tabs.get(""tab_general"");
    if (generalTab) {
        generalTab.setVisible(true);
        const section = generalTab.sections.get(""section_financials"");
        if (section) section.setVisible(true);
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "field_notifications",
                Title = "Form & Field Level Notifications",
                Category = "Form Fields & Control Manipulation",
                Description = "Display inline warnings, errors, or info banners at the form or specific field level.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/formcontext-ui/setformnotification",
                Tags = "notification, setnotification, clearformnotification, banner, error",
                Code = @"/**
 * Add and clear Form and Field Notifications
 * @param {XrmClientApi.FormContext} formContext
 */
function handleNotifications(formContext) {
    // 1. Form-Level Banner Notification ('ERROR' | 'WARNING' | 'INFO')
    formContext.ui.setFormNotification(
        ""Notice: Credit limit adjustments require manager approval before closing."",
        ""WARNING"",
        ""UNIQUE_NOTIFICATION_ID_001""
    );

    // To clear form notification:
    // formContext.ui.clearFormNotification(""UNIQUE_NOTIFICATION_ID_001"");

    // 2. Field-Level Error / Warning Badge
    const emailControl = formContext.getControl(""emailaddress1"");
    if (emailControl) {
        emailControl.setNotification(""Please verify company domain format (@contoso.com)"", ""NOTIF_EMAIL_FMT"");
        
        // To clear field notification:
        // emailControl.clearNotification(""NOTIF_EMAIL_FMT"");
    }
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "lookup_filter_presearch",
                Title = "Custom Lookup Filtering (addCustomFilter & addPreSearch)",
                Category = "Form Fields & Control Manipulation",
                Description = "Filter a lookup control dropdown to only show related records matching specific criteria dynamically.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/controls/addcustomfilter",
                Tags = "lookup, filter, presearch, addcustomfilter, dynamic",
                Code = @"/**
 * Apply dynamic filter to a Lookup Control on the form
 * @param {XrmClientApi.FormContext} formContext
 */
function setupDynamicLookupFilter(formContext) {
    const contactControl = formContext.getControl(""primarycontactid"");
    if (!contactControl) return;

    // Register preSearch handler
    contactControl.addPreSearch(() => {
        const accountId = formContext.data.entity.getId();
        if (!accountId) return;

        // Custom FetchXml filter: only contacts belonging to this account
        const fetchFilter = `<filter type=""and"">
            <condition attribute=""parentcustomerid"" operator=""eq"" value=""${accountId}"" />
            <condition attribute=""statecode"" operator=""eq"" value=""0"" />
        </filter>`;

        contactControl.addCustomFilter(fetchFilter, ""contact"");
        console.log(""Dynamic lookup filter applied for primarycontactid"");
    });
}"
            });

            // 4. NAVIGATION & DIALOGS
            _snippets.Add(new CodeSnippetItem
            {
                Id = "nav_dialogs",
                Title = "Xrm.Navigation Dialogs (Alert & Confirm)",
                Category = "Navigation & Dialogs",
                Description = "Modern asynchronous popup dialogs for user confirmation, alerts, and decision flows.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-navigation/openconfirmdialog",
                Tags = "dialog, alert, confirm, prompt, navigation",
                Code = @"/**
 * Open standard responsive Dataverse dialogs
 */
async function showUserDialogs() {
    // 1. Confirm Dialog (Yes / No)
    const confirmStrings = {
        text: ""Are you sure you want to recalculate and finalize the selected quote?"",
        title: ""Confirm Calculation"",
        confirmButtonLabel: ""Recalculate"",
        cancelButtonLabel: ""Cancel""
    };
    const confirmOptions = { height: 200, width: 450 };

    const response = await Xrm.Navigation.openConfirmDialog(confirmStrings, confirmOptions);
    if (!response.confirmed) {
        console.log(""User cancelled action."");
        return;
    }

    // 2. Alert Dialog
    const alertStrings = {
        text: ""Calculation completed successfully. 12 line items updated."",
        title: ""Operation Complete"",
        confirmButtonLabel: ""OK""
    };
    await Xrm.Navigation.openAlertDialog(alertStrings);
}"
            });

            _snippets.Add(new CodeSnippetItem
            {
                Id = "nav_openform",
                Title = "Xrm.Navigation.openForm (Main Form & Quick Create)",
                Category = "Navigation & Dialogs",
                Description = "Navigate to existing records or open Quick Create flyout with pre-populated field values.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-navigation/openform",
                Tags = "openform, quickcreate, navigate, form, parameters",
                Code = @"/**
 * Open record in Main Form or Quick Create flyout with default values
 * @param {string} entityName
 * @param {string} recordId
 */
function openRecordForm(entityName, recordId) {
    const entityFormOptions = {
        entityName: entityName,
        entityId: recordId,
        openInNewWindow: false
    };

    // To open as a flyout dialog or slide-out pane:
    // entityFormOptions.windowPosition = 2; // 1: Center dialog, 2: Side pane

    Xrm.Navigation.openForm(entityFormOptions).then(
        success => console.log(""Form opened successfully:"", success),
        error => console.error(""Failed to open form:"", error)
    );
}

/**
 * Open Quick Create with pre-populated parameters
 */
function openQuickCreateContact(parentAccountId, parentAccountName) {
    const entityFormOptions = {
        entityName: ""contact"",
        useQuickCreateForm: true
    };

    const formParameters = {
        parentcustomerid: parentAccountId,
        parentcustomeridname: parentAccountName,
        parentcustomeridtype: ""account"",
        telephone1: ""+1-555-0100""
    };

    Xrm.Navigation.openForm(entityFormOptions, formParameters).then(
        result => {
            if (result.savedEntityReference && result.savedEntityReference.length > 0) {
                console.log(""New record created via Quick Create:"", result.savedEntityReference[0].id);
            }
        },
        error => console.error(""Quick Create error:"", error)
    );
}"
            });

            // 5. USER CONTEXT, ROLES & UTILITIES
            _snippets.Add(new CodeSnippetItem
            {
                Id = "user_security_role_check",
                Title = "Check Current User Security Roles",
                Category = "User Context, Roles & Utilities",
                Description = "Helper function to determine if the currently logged-in user possesses a specific Security Role by name or ID.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-utility/getglobalcontext/user-settings",
                Tags = "security, role, user, permissions, admin",
                Code = @"/**
 * Check if the active logged-in user has a specific Security Role
 * @param {string} targetRoleName - Name of the security role (e.g. 'System Administrator')
 * @returns {Promise<boolean>}
 */
async function currentUserHasSecurityRole(targetRoleName) {
    const userSettings = Xrm.Utility.getGlobalContext().userSettings;
    const userRoles = userSettings.roles; // Collection of roles user belongs to

    // Check directly in loaded role collection
    let hasRole = false;
    userRoles.forEach(role => {
        if (role.name && role.name.toLowerCase() === targetRoleName.toLowerCase()) {
            hasRole = true;
        }
    });

    if (hasRole) return true;

    // Optional query to check user's roles via Dataverse Web API:
    try {
        const userId = userSettings.userId.replace(/[{}]/g, """");
        const options = `?$filter=systemuserid eq ${userId} and name eq '${targetRoleName}'`;
        const result = await Xrm.WebApi.online.retrieveMultipleRecords(""systemuserroles"", options);
        return result.entities.length > 0;
    } catch {
        return false;
    }
}

function logCurrentUserContext() {
    const userSettings = Xrm.Utility.getGlobalContext().userSettings;
    console.log(""Current User ID:"", userSettings.userId);
    console.log(""Current User Name:"", userSettings.userName);
    console.log(""Security Role Count:"", userSettings.securityRoles.length);
    console.log(""Organization URL:"", Xrm.Utility.getGlobalContext().getClientUrl());
}"
            });

            // 6. HTML WEB RESOURCE BRIDGE
            _snippets.Add(new CodeSnippetItem
            {
                Id = "html_d365_bridge",
                Title = "HTML Web Resource -> D365 Context Bridge",
                Category = "HTML Web Resource Bridge",
                Description = "Safe parent window context resolver for embedded HTML web resources to access Xrm and formContext.",
                DocumentationUrl = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/executioncontext/getformcontext",
                Tags = "html, iframe, parent, bridge, webresource, xrm",
                Code = @"/**
 * Safe Context Bridge for HTML Web Resources embedded in Dynamics 365 forms
 * Call this inside your HTML script block.
 */
function getD365Context() {
    let xrm = null;
    let formContext = null;

    if (typeof window.parent !== ""undefined"") {
        if (typeof window.parent.Xrm !== ""undefined"") {
            xrm = window.parent.Xrm;
        }
        // In modern Unified Interface forms, formContext can be acquired from parent:
        if (typeof window.parent.getContentFormContext === ""function"") {
            formContext = window.parent.getContentFormContext();
        } else if (xrm && typeof xrm.Page !== ""undefined"") {
            formContext = xrm.Page;
        }
    }

    if (!xrm && typeof Xrm !== ""undefined"") {
        xrm = Xrm;
    }

    return { Xrm: xrm, FormContext: formContext };
}

// Example usage inside HTML:
document.addEventListener(""DOMContentLoaded"", async () => {
    const { Xrm, FormContext } = getD365Context();
    if (!Xrm) {
        console.warn(""Running outside Dynamics 365 host frame."");
        return;
    }

    console.log(""Connected to Dynamics 365 from HTML Web Resource!"");
    // Now you can call Xrm.WebApi or read parent form fields:
    if (FormContext && FormContext.data && FormContext.data.entity) {
        const recordId = FormContext.data.entity.getId();
        console.log(""Host Record ID:"", recordId);
    }
});"
            });
        }
    }
}
