using System;
using System.IO;
using System.Text;

namespace WebResourceManagerStudio.Models
{
    public enum WebResourceTypeCode
    {
        Webpage = 1,     // HTML
        StyleSheet = 2,  // CSS
        Script = 3,      // JS
        Data = 4,        // XML
        Png = 5,
        Jpg = 6,
        Gif = 7,
        Xap = 8,
        Xsl = 9,
        Ico = 10,
        Svg = 11,
        Resx = 12
    }

    public class WebResourceItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int TypeCode { get; set; } = 3;
        public bool IsManaged { get; set; }
        public bool IsCustomizable { get; set; } = true;
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedByName { get; set; } = string.Empty;

        // Content management
        public string? Base64Content { get; set; }
        public string? TextContent { get; set; }
        public string? InitialContent { get; set; }
        public bool IsDirty => TextContent != null && InitialContent != null && TextContent != InitialContent;

        // Derived Path & Display Helpers
        public string VirtualPath
        {
            get
            {
                int lastSlash = Name.LastIndexOf('/');
                if (lastSlash < 0) lastSlash = Name.LastIndexOf('\\');
                return lastSlash > 0 ? Name.Substring(0, lastSlash) : string.Empty;
            }
        }

        public string FileName
        {
            get
            {
                int lastSlash = Name.LastIndexOf('/');
                if (lastSlash < 0) lastSlash = Name.LastIndexOf('\\');
                return lastSlash >= 0 && lastSlash < Name.Length - 1 ? Name.Substring(lastSlash + 1) : Name;
            }
        }

        public string TypeName => TypeCode switch
        {
            1 => "HTML Webpage",
            2 => "CSS Style Sheet",
            3 => "JavaScript (JS)",
            4 => "XML Data",
            5 => "PNG Image",
            6 => "JPG Image",
            7 => "GIF Image",
            8 => "XAP Silverlight",
            9 => "XSL Format",
            10 => "ICO Icon",
            11 => "SVG Vector",
            12 => "RESX Resource",
            _ => "Unknown"
        };

        public bool IsTextBased => TypeCode == 1 || TypeCode == 2 || TypeCode == 3 || TypeCode == 4 || TypeCode == 9 || TypeCode == 12;
        public bool IsImage => TypeCode == 5 || TypeCode == 6 || TypeCode == 7 || TypeCode == 10 || TypeCode == 11;
        public bool IsSvg => TypeCode == 11;
        public bool IsHtml => TypeCode == 1;
        public bool IsJavaScript => TypeCode == 3;

        public void SetContentFromBase64(string? b64)
        {
            Base64Content = b64;
            if (string.IsNullOrEmpty(b64))
            {
                TextContent = string.Empty;
                InitialContent = string.Empty;
                return;
            }

            try
            {
                byte[] bytes = Convert.FromBase64String(b64);
                if (IsTextBased)
                {
                    TextContent = Encoding.UTF8.GetString(bytes);
                    InitialContent = TextContent;
                }
            }
            catch
            {
                TextContent = string.Empty;
                InitialContent = string.Empty;
            }
        }

        public string GetBase64ForSaving()
        {
            if (IsTextBased && TextContent != null)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(TextContent);
                return Convert.ToBase64String(bytes);
            }
            return Base64Content ?? string.Empty;
        }

        public override string ToString() => $"{Name} ({TypeName})";
    }

    public class SolutionItem
    {
        public Guid SolutionId { get; set; }
        public string UniqueName { get; set; } = string.Empty;
        public string FriendlyName { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public bool IsManaged { get; set; }
        public string Prefix { get; set; } = string.Empty;

        public override string ToString() => $"{FriendlyName} [{UniqueName}] (v{Version})";
    }

    public class CodeLintIssue
    {
        public string Severity { get; set; } = "Warning"; // Deprecation, Warning, Error, Info
        public int LineNumber { get; set; }
        public string IssueTitle { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public string? FixTarget { get; set; }
        public string? FixReplacement { get; set; }
    }

    public enum SyncStatus
    {
        Synced,
        LocalModified,
        DataverseModified,
        LocalOnly,
        DataverseOnly
    }

    public class FolderSyncItem
    {
        public string LocalFilePath { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
        public string WebResourceName { get; set; } = string.Empty;
        public SyncStatus Status { get; set; } = SyncStatus.Synced;
        public DateTime LocalModified { get; set; }
        public DateTime? DataverseModified { get; set; }
        public string StatusSummary => Status switch
        {
            SyncStatus.Synced => "✓ Up to date",
            SyncStatus.LocalModified => "➔ Local is newer (Ready to Upload)",
            SyncStatus.DataverseModified => "⬅ Dataverse is newer (Download recommended)",
            SyncStatus.LocalOnly => "➕ New local file (Not in Dataverse)",
            SyncStatus.DataverseOnly => "☁ Cloud only (Missing locally)",
            _ => "Unknown"
        };
    }
}
