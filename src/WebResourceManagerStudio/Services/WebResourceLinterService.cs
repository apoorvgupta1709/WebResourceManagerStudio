using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using WebResourceManagerStudio.Models;

namespace WebResourceManagerStudio.Services
{
    public class WebResourceLinterService
    {
        public List<CodeLintIssue> LintJavaScript(string jsCode, string resourceName = "")
        {
            var issues = new List<CodeLintIssue>();
            if (string.IsNullOrWhiteSpace(jsCode)) return issues;

            string[] lines = jsCode.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int lineNum = i + 1;
                string trimmed = line.Trim();

                // Skip comments
                if (trimmed.StartsWith("//") || trimmed.StartsWith("/*") || trimmed.StartsWith("*"))
                {
                    continue;
                }

                // Rule 1: Deprecated Xrm.Page calls
                if (line.Contains("Xrm.Page."))
                {
                    string target = "Xrm.Page.";
                    string fix = "formContext.";
                    string title = "Deprecated 'Xrm.Page' API usage";
                    string rec = "Replace deprecated 'Xrm.Page' with 'executionContext.getFormContext()'. Pass execution context as first parameter in Form Event Handlers.";

                    if (line.Contains("Xrm.Page.context"))
                    {
                        target = "Xrm.Page.context";
                        fix = "Xrm.Utility.getGlobalContext()";
                        rec = "Replace 'Xrm.Page.context' with modern 'Xrm.Utility.getGlobalContext()'.";
                    }

                    issues.Add(new CodeLintIssue
                    {
                        ResourceName = resourceName,
                        Severity = "Deprecation",
                        LineNumber = lineNum,
                        IssueTitle = title,
                        Snippet = trimmed,
                        Recommendation = rec,
                        FixTarget = target,
                        FixReplacement = fix
                    });
                }

                // Rule 2: Synchronous XMLHttpRequest (blocking execution)
                if (Regex.IsMatch(line, @"\.open\s*\(\s*['""][A-Z]+['""]\s*,\s*[^,]+,\s*false\s*\)", RegexOptions.IgnoreCase))
                {
                    issues.Add(new CodeLintIssue
                    {
                        ResourceName = resourceName,
                        Severity = "Critical",
                        LineNumber = lineNum,
                        IssueTitle = "Blocking Synchronous XMLHttpRequest",
                        Snippet = trimmed,
                        Recommendation = "Synchronous XHR is deprecated by browser standards and severely degrades form responsiveness. Refactor to asynchronous XHR, fetch(), or Xrm.WebApi.",
                        FixTarget = ", false)",
                        FixReplacement = ", true)"
                    });
                }

                // Rule 3: Unsupported Direct DOM Manipulation
                if (Regex.IsMatch(line, @"(document\.getElementById|window\.parent\.document|\$\(['""]#)", RegexOptions.IgnoreCase))
                {
                    issues.Add(new CodeLintIssue
                    {
                        ResourceName = resourceName,
                        Severity = "Warning",
                        LineNumber = lineNum,
                        IssueTitle = "Unsupported Direct DOM Manipulation",
                        Snippet = trimmed,
                        Recommendation = "Direct access to CRM / Dataverse DOM elements is unsupported and breaks across platform updates. Use formContext.getControl() or client API methods instead."
                    });
                }

                // Rule 4: Leftover Debugger Statement
                if (Regex.IsMatch(line, @"\bdebugger\s*;", RegexOptions.IgnoreCase))
                {
                    issues.Add(new CodeLintIssue
                    {
                        ResourceName = resourceName,
                        Severity = "Warning",
                        LineNumber = lineNum,
                        IssueTitle = "Leftover 'debugger' Statement",
                        Snippet = trimmed,
                        Recommendation = "Remove 'debugger;' breakpoint statements before publishing web resources to production environments.",
                        FixTarget = "debugger;",
                        FixReplacement = "// debugger;"
                    });
                }

                // Rule 5: eval() usage (Security Risk)
                if (Regex.IsMatch(line, @"\beval\s*\(", RegexOptions.IgnoreCase))
                {
                    issues.Add(new CodeLintIssue
                    {
                        ResourceName = resourceName,
                        Severity = "Error",
                        LineNumber = lineNum,
                        IssueTitle = "Insecure eval() Execution",
                        Snippet = trimmed,
                        Recommendation = "Using eval() introduces remote code execution / XSS vulnerabilities. Use JSON.parse() or standard property access instead."
                    });
                }
            }

            return issues;
        }
    }
}
