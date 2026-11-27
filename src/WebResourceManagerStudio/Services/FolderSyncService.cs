using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WebResourceManagerStudio.Models;

namespace WebResourceManagerStudio.Services
{
    public class FolderSyncService
    {
        public List<FolderSyncItem> ScanLocalFolder(string folderPath, List<WebResourceItem> dataverseResources)
        {
            var results = new List<FolderSyncItem>();
            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath)) return results;

            var dvLookupByName = dataverseResources.ToDictionary(r => r.Name, r => r, StringComparer.OrdinalIgnoreCase);
            var dvLookupByFileName = dataverseResources.GroupBy(r => r.FileName, StringComparer.OrdinalIgnoreCase)
                                                       .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var localFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);

            var matchedDvIds = new HashSet<Guid>();

            foreach (var file in localFiles)
            {
                var fi = new FileInfo(file);
                string ext = fi.Extension.ToLowerInvariant();
                if (ext == ".git" || ext == ".vs" || ext == ".user" || ext == ".pdb" || ext == ".dll") continue;

                string relative = file.Substring(folderPath.Length).TrimStart('\\', '/').Replace('\\', '/');

                WebResourceItem? matched = null;

                // Match 1: Exact relative path match
                if (dvLookupByName.TryGetValue(relative, out var m1))
                {
                    matched = m1;
                }
                // Match 2: File name match
                else if (dvLookupByFileName.TryGetValue(fi.Name, out var m2))
                {
                    matched = m2;
                }

                if (matched != null)
                {
                    matchedDvIds.Add(matched.Id);
                    DateTime localUtc = fi.LastWriteTimeUtc;
                    DateTime dvUtc = matched.ModifiedOn?.ToUniversalTime() ?? DateTime.MinValue;

                    SyncStatus status = SyncStatus.Synced;
                    if (localUtc > dvUtc.AddSeconds(5))
                    {
                        status = SyncStatus.LocalModified;
                    }
                    else if (dvUtc > localUtc.AddSeconds(5))
                    {
                        status = SyncStatus.DataverseModified;
                    }

                    results.Add(new FolderSyncItem
                    {
                        LocalFilePath = file,
                        RelativePath = relative,
                        WebResourceName = matched.Name,
                        Status = status,
                        LocalModified = fi.LastWriteTime,
                        DataverseModified = matched.ModifiedOn
                    });
                }
                else
                {
                    results.Add(new FolderSyncItem
                    {
                        LocalFilePath = file,
                        RelativePath = relative,
                        WebResourceName = relative,
                        Status = SyncStatus.LocalOnly,
                        LocalModified = fi.LastWriteTime,
                        DataverseModified = null
                    });
                }
            }

            // Check for Dataverse resources missing locally
            foreach (var r in dataverseResources)
            {
                if (!matchedDvIds.Contains(r.Id))
                {
                    results.Add(new FolderSyncItem
                    {
                        LocalFilePath = Path.Combine(folderPath, r.Name.Replace('/', Path.DirectorySeparatorChar)),
                        RelativePath = r.Name,
                        WebResourceName = r.Name,
                        Status = SyncStatus.DataverseOnly,
                        LocalModified = DateTime.MinValue,
                        DataverseModified = r.ModifiedOn
                    });
                }
            }

            return results.OrderBy(s => s.Status == SyncStatus.LocalModified ? 0 :
                                        s.Status == SyncStatus.DataverseModified ? 1 :
                                        s.Status == SyncStatus.LocalOnly ? 2 : 3).ToList();
        }

        public void ExportWebResourcesToFolder(string targetFolder, List<WebResourceItem> resources, WebResourceDataService dataService, Action<int, string>? progress = null)
        {
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            for (int i = 0; i < resources.Count; i++)
            {
                var r = resources[i];
                progress?.Invoke((int)((i + 1) * 100.0 / resources.Count), $"Exporting {r.Name}...");

                string b64 = r.Base64Content ?? (dataService != null ? dataService.RetrieveWebResourceContent(r.Id) : string.Empty);
                if (string.IsNullOrEmpty(b64)) continue;

                byte[] bytes = Convert.FromBase64String(b64);
                string relativeFilePath = r.Name.Replace('/', Path.DirectorySeparatorChar);
                string fullPath = Path.Combine(targetFolder, relativeFilePath);

                string? dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                File.WriteAllBytes(fullPath, bytes);
            }
        }
    }
}
