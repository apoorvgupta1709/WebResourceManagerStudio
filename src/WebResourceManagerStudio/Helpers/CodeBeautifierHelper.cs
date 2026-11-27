using System;
using System.Text;
using System.Text.RegularExpressions;

namespace WebResourceManagerStudio.Helpers
{
    public static class CodeBeautifierHelper
    {
        public static string Beautify(string code, string fileType)
        {
            if (string.IsNullOrWhiteSpace(code)) return code;

            if (fileType.Equals("json", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    // Basic JSON indentation
                    var sb = new StringBuilder();
                    int indent = 0;
                    bool inQuote = false;

                    for (int i = 0; i < code.Length; i++)
                    {
                        char ch = code[i];
                        if (ch == '"' && (i == 0 || code[i - 1] != '\\')) inQuote = !inQuote;

                        if (!inQuote)
                        {
                            if (ch == '{' || ch == '[')
                            {
                                sb.Append(ch);
                                sb.AppendLine();
                                indent++;
                                sb.Append(new string(' ', indent * 2));
                                continue;
                            }
                            if (ch == '}' || ch == ']')
                            {
                                sb.AppendLine();
                                indent = Math.Max(0, indent - 1);
                                sb.Append(new string(' ', indent * 2));
                                sb.Append(ch);
                                continue;
                            }
                            if (ch == ',')
                            {
                                sb.Append(ch);
                                sb.AppendLine();
                                sb.Append(new string(' ', indent * 2));
                                continue;
                            }
                            if (ch == ':')
                            {
                                sb.Append(": ");
                                continue;
                            }
                        }
                        sb.Append(ch);
                    }
                    return sb.ToString().Trim();
                }
                catch { return code; }
            }

            // General JS / CSS / HTML formatting
            var lines = code.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            var result = new StringBuilder();
            int currentIndent = 0;

            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line))
                {
                    result.AppendLine();
                    continue;
                }

                if (line.StartsWith("}") || line.StartsWith("]") || line.StartsWith("</"))
                {
                    currentIndent = Math.Max(0, currentIndent - 1);
                }

                result.Append(new string(' ', currentIndent * 4));
                result.AppendLine(line);

                if (line.EndsWith("{") || line.EndsWith("[") || (line.StartsWith("<") && !line.StartsWith("</") && line.EndsWith(">") && !line.EndsWith("/>")))
                {
                    currentIndent++;
                }
            }

            return result.ToString().TrimEnd();
        }

        public static string Compress(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return code;

            // Strip single-line comments
            var withoutComments = Regex.Replace(code, @"//.*$", "", RegexOptions.Multiline);
            // Replace multiple whitespaces and newlines with a single space
            var compressed = Regex.Replace(withoutComments, @"\s+", " ").Trim();
            // Remove spaces around operators
            compressed = Regex.Replace(compressed, @"\s*([{};,:])\s*", "$1");
            return compressed;
        }
    }
}
