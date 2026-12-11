using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using McTools.Xrm.Connection;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;
using WebResourceManagerStudio.Helpers;
using WebResourceManagerStudio.Models;
using WebResourceManagerStudio.Services;

namespace WebResourceManagerStudio.UI
{
    public partial class WebResourceManagerControl : PluginControlBase, IPayPalPlugin
    {
        public string DonationDescription => "Support WebResource Manager Studio & Unlock Pro Features";
        public string EmailAccount => "https://github.com/sponsors/apoorvgupta1709";
        private WebResourceDataService? _dataService;
        private readonly WebResourceLinterService _linterService = new WebResourceLinterService();
        private readonly FolderSyncService _syncService = new FolderSyncService();
        private readonly WebResourceCodingAssistService _codingAssistService = new WebResourceCodingAssistService();

        private List<SolutionItem> _solutions = new List<SolutionItem>();
        private List<WebResourceItem> _allResources = new List<WebResourceItem>();
        private List<WebResourceItem> _filteredResources = new List<WebResourceItem>();
        private WebResourceItem? _activeResource = null;

        private List<CodeLintIssue> _currentIssues = new List<CodeLintIssue>();
        private List<FolderSyncItem> _currentSyncItems = new List<FolderSyncItem>();

        private bool _isUpdatingCode = false;

        public WebResourceManagerControl()
        {
            InitializeComponent();
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName = "", object? parameter = null)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                _dataService = new WebResourceDataService(newService);
                lblStatus.Text = $"Connected to {detail?.ConnectionName ?? "Dataverse"}. Loading web resources...";
                LoadInitialData();
            }
        }

        private void WebResourceManagerControl_Load(object sender, EventArgs e)
        {
            try
            {
                wbHtmlPreview.ScriptErrorsSuppressed = true;
            }
            catch {}

            SetupLinterGrid();
            SetupSyncGrid();
            SetupCodingAssist();

            cbTypeFilter.SelectedIndex = 0;

            if (Service != null)
            {
                _dataService = new WebResourceDataService(Service);
                LoadInitialData();
            }
            else
            {
                lblStatus.Text = "Please connect to Dataverse to explore and edit web resources.";
            }
        }

        private void SetupLinterGrid()
        {
            dgvLinter.AutoGenerateColumns = false;
            dgvLinter.Columns.Clear();
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ResourceName", HeaderText = "Web Resource", Width = 180 });
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Severity", HeaderText = "Severity", Width = 95 });
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LineNumber", HeaderText = "Line #", Width = 70 });
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IssueTitle", HeaderText = "Issue Category", Width = 220 });
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Snippet", HeaderText = "Code Snippet", Width = 250 });
            dgvLinter.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Recommendation", HeaderText = "Prescribed Remediation", Width = 340 });
        }

        private void SetupSyncGrid()
        {
            dgvSync.AutoGenerateColumns = false;
            dgvSync.Columns.Clear();
            dgvSync.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RelativePath", HeaderText = "Relative Path / File", Width = 260 });
            dgvSync.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "WebResourceName", HeaderText = "Matched Dataverse Resource", Width = 280 });
            dgvSync.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StatusSummary", HeaderText = "Sync Status", Width = 200 });
            dgvSync.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LocalModified", HeaderText = "Local Last Modified", Width = 170 });
            dgvSync.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DataverseModified", HeaderText = "Dataverse Last Modified", Width = 170 });
        }

        private void LoadInitialData()
        {
            if (_dataService == null) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Retrieving Dataverse solutions and web resources...";

            // Remember previous solution selection if any
            Guid? prevSolId = (cbSolutionFilter.SelectedItem is SolutionItem sItem) ? sItem.SolutionId : (Guid?)null;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading web resource catalog...",
                Work = (worker, args) =>
                {
                    worker.ReportProgress(15, "Loading solutions...");
                    var solutions = _dataService.RetrieveSolutions();

                    worker.ReportProgress(35, "Mapping web resources to solutions...");
                    var resToSolMap = _dataService.RetrieveResourceToSolutionsMap((pct, msg) => worker.ReportProgress(pct, msg));

                    worker.ReportProgress(55, "Loading web resources catalog...");
                    var resources = _dataService.RetrieveWebResources(null, false, resToSolMap, (pct, msg) => worker.ReportProgress(pct, msg));

                    args.Result = Tuple.Create(solutions, resources);
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Loading...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to load web resources: {args.Error.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Metadata load failed.";
                        return;
                    }

                    var tuple = (Tuple<List<SolutionItem>, List<WebResourceItem>>)args.Result;
                    _solutions = tuple.Item1;
                    _allResources = tuple.Item2;

                    // Populate solutions filter
                    cbSolutionFilter.Items.Clear();
                    cbSolutionFilter.Items.Add("All Solutions (Global Catalog)");
                    int selectedIdx = 0;
                    for (int i = 0; i < _solutions.Count; i++)
                    {
                        var s = _solutions[i];
                        cbSolutionFilter.Items.Add(s);
                        if (prevSolId.HasValue && s.SolutionId == prevSolId.Value)
                        {
                            selectedIdx = i + 1;
                        }
                    }
                    cbSolutionFilter.SelectedIndex = selectedIdx;

                    ApplyFiltersAndBuildTree();
                    lblStatus.Text = $"Catalog loaded: {_allResources.Count} web resources across {_solutions.Count} solutions.";
                }
            });
        }

        private void ApplyFiltersAndBuildTree()
        {
            string search = txtSearchTree.Text.Trim();
            bool customOnly = chkCustomOnly.Checked;
            bool hideSystem = chkHideSystem.Checked;
            int typeIdx = cbTypeFilter.SelectedIndex;

            Guid? solId = null;
            if (cbSolutionFilter.SelectedItem is SolutionItem selectedSol)
            {
                solId = selectedSol.SolutionId;
                lblCardSolutionVal.Text = selectedSol.FriendlyName;
            }
            else
            {
                lblCardSolutionVal.Text = "All Solutions";
            }

            _filteredResources = _allResources.Where(r =>
            {
                // 1. Filter by Target Solution
                if (solId.HasValue && solId.Value != Guid.Empty)
                {
                    if (!r.SolutionIds.Contains(solId.Value))
                    {
                        return false;
                    }
                }

                // 2. Custom Only Filter (Exclude Managed and System resources)
                if (customOnly && (r.IsManaged || r.IsSystemResource))
                {
                    return false;
                }

                // 3. Hide System Libraries Filter
                if (hideSystem && r.IsSystemResource)
                {
                    return false;
                }

                // 4. Type Filter
                if (typeIdx > 0)
                {
                    bool matchType = typeIdx switch
                    {
                        1 => r.TypeCode == 3, // JS
                        2 => r.TypeCode == 1, // HTML
                        3 => r.TypeCode == 2, // CSS
                        4 => r.TypeCode == 11, // SVG
                        5 => r.TypeCode == 5 || r.TypeCode == 6 || r.TypeCode == 7 || r.TypeCode == 10, // Images
                        6 => r.TypeCode == 4, // XML/JSON
                        7 => r.TypeCode == 12, // RESX
                        _ => true
                    };
                    if (!matchType) return false;
                }

                // 5. Search Text Filter
                if (!string.IsNullOrEmpty(search))
                {
                    if (r.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0 &&
                        r.DisplayName.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        return false;
                    }
                }

                return true;
            }).ToList();

            lblCardTotalVal.Text = $"{_filteredResources.Count:N0} Resources";
            UpdateDirtyBadge();

            // Populate TreeView with folder hierarchy
            tvWebResources.BeginUpdate();
            tvWebResources.Nodes.Clear();

            var rootNodes = new Dictionary<string, TreeNode>(StringComparer.OrdinalIgnoreCase);

            foreach (var r in _filteredResources)
            {
                string path = r.VirtualPath;

                if (string.IsNullOrEmpty(path))
                {
                    // Root item
                    var leaf = new TreeNode(r.FileName) { Tag = r };
                    if (r.IsDirty) leaf.NodeFont = new Font(tvWebResources.Font, FontStyle.Bold);
                    tvWebResources.Nodes.Add(leaf);
                }
                else
                {
                    // Navigate or create folder hierarchy
                    string[] segments = path.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                    string accumulated = "";
                    TreeNode? current = null;

                    for (int i = 0; i < segments.Length; i++)
                    {
                        string seg = segments[i];
                        accumulated = string.IsNullOrEmpty(accumulated) ? seg : accumulated + "/" + seg;

                        if (current == null)
                        {
                            if (!rootNodes.TryGetValue(accumulated, out current))
                            {
                                current = new TreeNode(seg) { ForeColor = Color.FromArgb(71, 85, 105) };
                                rootNodes[accumulated] = current;
                                tvWebResources.Nodes.Add(current);
                            }
                        }
                        else
                        {
                            TreeNode? child = null;
                            foreach (TreeNode sub in current.Nodes)
                            {
                                if (sub.Text.Equals(seg, StringComparison.OrdinalIgnoreCase) && sub.Tag == null)
                                {
                                    child = sub;
                                    break;
                                }
                            }
                            if (child == null)
                            {
                                child = new TreeNode(seg) { ForeColor = Color.FromArgb(71, 85, 105) };
                                current.Nodes.Add(child);
                            }
                            current = child;
                        }
                    }

                    var leafNode = new TreeNode(r.FileName) { Tag = r };
                    if (r.IsDirty) leafNode.NodeFont = new Font(tvWebResources.Font, FontStyle.Bold);
                    current?.Nodes.Add(leafNode);
                }
            }

            tvWebResources.ExpandAll();
            tvWebResources.EndUpdate();

            // Synchronize active editor content with filtered selection
            if (_filteredResources.Count > 0)
            {
                if (_activeResource == null || !_filteredResources.Contains(_activeResource))
                {
                    TreeNode? firstLeaf = FindFirstLeafNode(tvWebResources.Nodes);
                    if (firstLeaf?.Tag is WebResourceItem firstRes)
                    {
                        tvWebResources.SelectedNode = firstLeaf;
                        LoadResourceIntoEditor(firstRes);
                    }
                }
            }
            else
            {
                ClearEditor();
            }
        }

        private TreeNode? FindFirstLeafNode(TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Tag is WebResourceItem) return node;
                if (node.Nodes.Count > 0)
                {
                    var child = FindFirstLeafNode(node.Nodes);
                    if (child != null) return child;
                }
            }
            return null;
        }

        private void ClearEditor()
        {
            _activeResource = null;
            lblActiveFilePath.Text = "No web resources match current filter";
            lblActiveFileMeta.Text = string.Empty;
            _isUpdatingCode = true;
            try
            {
                txtCodeEditor.Text = string.Empty;
                txtCodeEditor.ReadOnly = true;
                UpdateLineNumbers();
                wbHtmlPreview.Visible = false;
                picImagePreview.Visible = false;
                _currentIssues.Clear();
                dgvLinter.DataSource = null;
                lblCardLinterVal.Text = "0 Warnings";
                lblCardLinterVal.ForeColor = Color.FromArgb(16, 185, 129);
            }
            finally
            {
                _isUpdatingCode = false;
            }
        }

        private void tvWebResources_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is WebResourceItem resource)
            {
                LoadResourceIntoEditor(resource);
            }
        }

        private void LoadResourceIntoEditor(WebResourceItem resource)
        {
            _activeResource = resource;
            lblActiveFilePath.Text = $"{resource.Name} ({resource.TypeName})";
            lblActiveFileMeta.Text = $"Modified: {resource.ModifiedOn?.ToString("g") ?? "N/A"} | {(resource.IsManaged ? "Managed 🔒" : "Unmanaged ✏")}";

            if (resource.TextContent == null && resource.Base64Content == null && _dataService != null)
            {
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = $"Loading content for '{resource.Name}'...";

                WorkAsync(new WorkAsyncInfo
                {
                    Message = "Loading web resource content...",
                    Work = (worker, args) =>
                    {
                        args.Result = _dataService.RetrieveWebResourceContent(resource.Id);
                    },
                    PostWorkCallBack = (args) =>
                    {
                        progressBar.Visible = false;
                        if (args.Error == null && args.Result is string b64)
                        {
                            resource.SetContentFromBase64(b64);
                            DisplayActiveContent();
                        }
                    }
                });
            }
            else
            {
                DisplayActiveContent();
            }
        }

        private void DisplayActiveContent()
        {
            if (_activeResource == null) return;

            _isUpdatingCode = true;
            try
            {
                if (_activeResource.IsTextBased)
                {
                    txtCodeEditor.Text = _activeResource.TextContent ?? string.Empty;
                    txtCodeEditor.ReadOnly = _activeResource.IsManaged;
                    UpdateLineNumbers();

                    // HTML Live Preview
                    if (_activeResource.IsHtml)
                    {
                        wbHtmlPreview.Visible = true;
                        picImagePreview.Visible = false;
                        if (!splitEditorPreview.Panel2Collapsed)
                        {
                            UpdateHtmlPreviewSafe(_activeResource.TextContent ?? "");
                        }
                    }
                    // SVG Live Preview
                    else if (_activeResource.IsSvg)
                    {
                        wbHtmlPreview.Visible = true;
                        picImagePreview.Visible = false;
                        if (!splitEditorPreview.Panel2Collapsed)
                        {
                            UpdateHtmlPreviewSafe($"<html><body style='margin:0;display:flex;align-items:center;justify-content:center;height:100vh;background:#F8FAFC;'>{_activeResource.TextContent}</body></html>");
                        }
                    }
                    else
                    {
                        wbHtmlPreview.Visible = false;
                        picImagePreview.Visible = false;
                    }

                    // JavaScript Linter
                    if (_activeResource.IsJavaScript)
                    {
                        RunLinterOnActiveCode();
                    }
                }
                else if (_activeResource.IsImage)
                {
                    txtCodeEditor.Text = $"/* Binary Image Asset: {_activeResource.TypeName} */\n/* Size: {_activeResource.Base64Content?.Length ?? 0} base64 chars */";
                    txtCodeEditor.ReadOnly = true;
                    UpdateLineNumbers();

                    wbHtmlPreview.Visible = false;
                    picImagePreview.Visible = true;

                    if (!string.IsNullOrEmpty(_activeResource.Base64Content))
                    {
                        try
                        {
                            byte[] bytes = Convert.FromBase64String(_activeResource.Base64Content);
                            using var ms = new MemoryStream(bytes);
                            picImagePreview.Image = Image.FromStream(ms);
                        }
                        catch
                        {
                            picImagePreview.Image = null;
                        }
                    }
                }

                // Update Diff Views
                txtDiffPublished.Text = _activeResource.InitialContent ?? "";
                txtDiffWorking.Text = _activeResource.TextContent ?? "";
                lblDiffSummary.Text = _activeResource.IsDirty ? "⚠️ Working version contains unsaved/unpublished changes!" : "✓ Working version matches currently published Dataverse copy.";
            }
            finally
            {
                _isUpdatingCode = false;
            }
        }

        private void txtCodeEditor_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingCode || _activeResource == null || !_activeResource.IsTextBased) return;

            _activeResource.TextContent = txtCodeEditor.Text;
            UpdateLineNumbers();
            UpdateDirtyBadge();

            txtDiffWorking.Text = txtCodeEditor.Text;
            lblDiffSummary.Text = _activeResource.IsDirty ? "⚠️ Working version contains unsaved/unpublished changes!" : "✓ Working version matches currently published Dataverse copy.";

            if (_activeResource.IsJavaScript)
            {
                RunLinterOnActiveCode();
            }
        }

        private void UpdateLineNumbers()
        {
            int lineCount = txtCodeEditor.Lines.Length;
            if (lineCount == 0) lineCount = 1;

            var sb = new StringBuilder();
            for (int i = 1; i <= lineCount; i++)
            {
                sb.AppendLine(i.ToString());
            }
            txtLineNumbers.Text = sb.ToString();
        }

        private void txtCodeEditor_VScroll(object sender, EventArgs e)
        {
            // Sync line numbers scrolling
            int firstChar = txtCodeEditor.GetCharIndexFromPosition(new Point(0, 0));
            int line = txtCodeEditor.GetLineFromCharIndex(firstChar);
            txtLineNumbers.SelectionStart = txtLineNumbers.GetFirstCharIndexFromLine(line);
            txtLineNumbers.ScrollToCaret();
        }

        private void UpdateDirtyBadge()
        {
            int dirtyCount = _allResources.Count(r => r.IsDirty);
            lblCardDirtyVal.Text = $"{dirtyCount} Pending";
            tsbSave.Enabled = _activeResource != null && _activeResource.IsDirty;
            tsbPublishAll.Enabled = dirtyCount > 0;
        }

        private void RunLinterOnActiveCode()
        {
            if (_activeResource == null || string.IsNullOrEmpty(_activeResource.TextContent))
            {
                _currentIssues.Clear();
                dgvLinter.DataSource = null;
                lblCardLinterVal.Text = "0 Warnings";
                lblCardLinterVal.ForeColor = Color.FromArgb(16, 185, 129);
                lblLinterSummary.Text = "Code analysis: Please select a JavaScript (*.js) or HTML (*.html) web resource.";
                return;
            }

            // Support both JavaScript and HTML web resources
            if (!_activeResource.IsJavaScript && !_activeResource.IsHtml)
            {
                _currentIssues.Clear();
                dgvLinter.DataSource = null;
                lblCardLinterVal.Text = "0 Warnings";
                lblCardLinterVal.ForeColor = Color.FromArgb(16, 185, 129);
                lblLinterSummary.Text = $"Code analysis: '{_activeResource.FileName}' is a {_activeResource.TypeName}. Only scripts and HTML web resources contain executable code.";
                return;
            }

            _currentIssues = _linterService.LintJavaScript(_activeResource.TextContent ?? string.Empty, _activeResource.FileName);
            dgvLinter.DataSource = null;
            dgvLinter.DataSource = _currentIssues;

            if (_currentIssues.Count > 0)
            {
                lblCardLinterVal.Text = $"{_currentIssues.Count} Warnings";
                lblCardLinterVal.ForeColor = Color.FromArgb(239, 68, 68);
                lblLinterSummary.Text = $"⚠ Found {_currentIssues.Count} issue(s) in '{_activeResource.FileName}'. Click 'Apply Selected Fix' or double-click row to navigate.";
            }
            else
            {
                lblCardLinterVal.Text = "0 Warnings";
                lblCardLinterVal.ForeColor = Color.FromArgb(16, 185, 129);
                lblLinterSummary.Text = $"✓ Code Quality Passed: 0 deprecation or anti-pattern issues detected in '{_activeResource.FileName}'. Code is 100% compliant!";
            }
        }

        private void tsbSave_Click(object sender, EventArgs e)
        {
            if (_activeResource == null || _dataService == null) return;

            string b64 = _activeResource.GetBase64ForSaving();
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Saving '{_activeResource.Name}' draft to Dataverse...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Saving web resource draft...",
                Work = (worker, args) =>
                {
                    _dataService.SaveWebResourceContent(_activeResource.Id, b64);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to save: {args.Error.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _activeResource.InitialContent = _activeResource.TextContent;
                    UpdateDirtyBadge();
                    lblStatus.Text = $"Saved draft for '{_activeResource.Name}'. Click 'Publish' to make live.";
                }
            });
        }

        private void tsbPublish_Click(object sender, EventArgs e)
        {
            if (_activeResource == null || _dataService == null) return;

            string b64 = _activeResource.GetBase64ForSaving();
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Saving and publishing '{_activeResource.Name}'...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Publishing web resource...",
                Work = (worker, args) =>
                {
                    _dataService.SaveWebResourceContent(_activeResource.Id, b64);
                    _dataService.PublishWebResource(_activeResource.Id);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to publish: {args.Error.Message}", "Publish Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _activeResource.InitialContent = _activeResource.TextContent;
                    UpdateDirtyBadge();
                    MessageBox.Show($"Web resource '{_activeResource.Name}' published successfully to Dataverse!", "Published", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"Successfully published '{_activeResource.Name}'.";
                }
            });
        }

        private void tsbPublishAll_Click(object sender, EventArgs e)
        {
            if (_dataService == null) return;
            var dirtyResources = _allResources.Where(r => r.IsDirty).ToList();
            if (dirtyResources.Count == 0)
            {
                MessageBox.Show("No unsaved/dirty web resources found to publish.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to save and publish all {dirtyResources.Count} modified web resource(s) to Dataverse in a single batch?",
                "Confirm Batch Publish",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Batch saving and publishing {dirtyResources.Count} web resources...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Batch publishing web resources...",
                Work = (worker, args) =>
                {
                    foreach (var r in dirtyResources)
                    {
                        _dataService.SaveWebResourceContent(r.Id, r.GetBase64ForSaving());
                    }
                    _dataService.PublishAll(dirtyResources.Select(r => r.Id));
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Batch publish failed: {args.Error.Message}", "Publish Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    foreach (var r in dirtyResources)
                    {
                        r.InitialContent = r.TextContent;
                    }
                    UpdateDirtyBadge();
                    MessageBox.Show($"Successfully saved and published all {dirtyResources.Count} web resources!", "Batch Publish Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"Batch publish complete ({dirtyResources.Count} resources).";
                }
            });
        }

        private void tsbBeautify_Click(object sender, EventArgs e)
        {
            if (_activeResource == null || !_activeResource.IsTextBased || string.IsNullOrEmpty(txtCodeEditor.Text)) return;

            string ext = _activeResource.FileName.Contains('.') ? _activeResource.FileName.Split('.').Last() : "js";
            string formatted = CodeBeautifierHelper.Beautify(txtCodeEditor.Text, ext);
            txtCodeEditor.Text = formatted;
            lblStatus.Text = $"Formatted and beautified '{_activeResource.FileName}'.";
        }

        private void tsbCompress_Click(object sender, EventArgs e)
        {
            if (_activeResource == null || !_activeResource.IsTextBased || string.IsNullOrEmpty(txtCodeEditor.Text)) return;

            string compressed = CodeBeautifierHelper.Compress(txtCodeEditor.Text);
            txtCodeEditor.Text = compressed;
            lblStatus.Text = $"Minified and compressed '{_activeResource.FileName}'.";
        }

        private void UpdateHtmlPreviewSafe(string htmlContent)
        {
            try
            {
                wbHtmlPreview.ScriptErrorsSuppressed = true;
                if (wbHtmlPreview.IsBusy)
                {
                    wbHtmlPreview.Stop();
                }
                wbHtmlPreview.DocumentText = htmlContent;
            }
            catch
            {
                // Suppress COMException (0x800700AA) during rapid state transitions
            }
        }

        private void tsbTogglePreview_Click(object sender, EventArgs e)
        {
            splitEditorPreview.Panel2Collapsed = !splitEditorPreview.Panel2Collapsed;
            if (!splitEditorPreview.Panel2Collapsed && _activeResource != null)
            {
                if (_activeResource.IsHtml)
                {
                    wbHtmlPreview.Visible = true;
                    picImagePreview.Visible = false;
                    UpdateHtmlPreviewSafe(_activeResource.TextContent ?? "");
                }
                else if (_activeResource.IsSvg)
                {
                    wbHtmlPreview.Visible = true;
                    picImagePreview.Visible = false;
                    UpdateHtmlPreviewSafe($"<html><body style='margin:0;display:flex;align-items:center;justify-content:center;height:100vh;background:#F8FAFC;'>{_activeResource.TextContent}</body></html>");
                }
                else if (_activeResource.IsImage)
                {
                    wbHtmlPreview.Visible = false;
                    picImagePreview.Visible = true;
                }
            }
        }

        private void tsbRunLinter_Click(object sender, EventArgs e)
        {
            tabControlEditor.SelectedTab = tabLinter;
            RunLinterOnActiveCode();
        }

        private void btnScanAllSolution_Click(object sender, EventArgs e)
        {
            if (_dataService == null) return;

            var listToScan = (_filteredResources.Count > 0 ? _filteredResources : _allResources)
                .Where(r => r.IsJavaScript || r.IsHtml).ToList();

            if (listToScan.Count == 0)
            {
                MessageBox.Show("No JavaScript or HTML web resources found to audit in current filter.", "Scan All", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Auditing {listToScan.Count} web resources for D365 code quality...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Scanning solution web resources for deprecations...",
                Work = (worker, args) =>
                {
                    worker.WorkerReportsProgress = true;
                    var allIssues = new List<CodeLintIssue>();
                    for (int i = 0; i < listToScan.Count; i++)
                    {
                        var r = listToScan[i];
                        if (worker.WorkerReportsProgress)
                        {
                            try { worker.ReportProgress((int)((i + 1) * 100.0 / listToScan.Count), $"Analyzing {r.FileName}..."); } catch {}
                        }

                        string content = r.TextContent ?? string.Empty;
                        if (string.IsNullOrEmpty(content) && _dataService != null)
                        {
                            string b64 = _dataService.RetrieveWebResourceContent(r.Id);
                            r.SetContentFromBase64(b64);
                            content = r.TextContent ?? string.Empty;
                        }

                        var fileIssues = _linterService.LintJavaScript(content, r.FileName);
                        allIssues.AddRange(fileIssues);
                    }
                    args.Result = allIssues;
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Scanning web resources...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Audit failed: {args.Error.Message}", "Linter Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _currentIssues = (List<CodeLintIssue>)args.Result;
                    dgvLinter.DataSource = null;
                    dgvLinter.DataSource = _currentIssues;

                    if (_currentIssues.Count > 0)
                    {
                        lblCardLinterVal.Text = $"{_currentIssues.Count} Warnings";
                        lblCardLinterVal.ForeColor = Color.FromArgb(239, 68, 68);
                        lblLinterSummary.Text = $"⚠ Solution Audit: Found {_currentIssues.Count} issue(s) across {listToScan.Count} web resources. Double-click any row to jump to code.";
                    }
                    else
                    {
                        lblCardLinterVal.Text = "0 Warnings";
                        lblCardLinterVal.ForeColor = Color.FromArgb(16, 185, 129);
                        lblLinterSummary.Text = $"✓ Solution Audit Passed: Scanned all {listToScan.Count} web resources. 0 deprecations or anti-patterns detected!";
                    }

                    lblStatus.Text = $"Audit complete: {_currentIssues.Count} issue(s) detected across {listToScan.Count} files.";
                }
            });
        }

        private void dgvLinter_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentIssues.Count) return;
            var issue = _currentIssues[e.RowIndex];

            if (!string.IsNullOrEmpty(issue.ResourceName))
            {
                var targetRes = _allResources.FirstOrDefault(r => r.Name.Equals(issue.ResourceName, StringComparison.OrdinalIgnoreCase) || r.FileName.Equals(issue.ResourceName, StringComparison.OrdinalIgnoreCase));
                if (targetRes != null && targetRes != _activeResource)
                {
                    LoadResourceIntoEditor(targetRes);
                }
            }

            tabControlEditor.SelectedTab = tabCodeEditor;

            if (issue.LineNumber > 0 && txtCodeEditor.Lines.Length >= issue.LineNumber)
            {
                try
                {
                    int charIndex = txtCodeEditor.GetFirstCharIndexFromLine(issue.LineNumber - 1);
                    if (charIndex >= 0)
                    {
                        txtCodeEditor.Select(charIndex, txtCodeEditor.Lines[issue.LineNumber - 1].Length);
                        txtCodeEditor.ScrollToCaret();
                        txtCodeEditor.Focus();
                    }
                }
                catch {}
            }
        }

        private void btnApplyQuickFix_Click(object sender, EventArgs e)
        {
            if (dgvLinter.CurrentRow?.DataBoundItem is CodeLintIssue issue && !string.IsNullOrEmpty(issue.FixTarget) && !string.IsNullOrEmpty(issue.FixReplacement))
            {
                if (txtCodeEditor.Text.Contains(issue.FixTarget))
                {
                    txtCodeEditor.Text = txtCodeEditor.Text.Replace(issue.FixTarget, issue.FixReplacement);
                    MessageBox.Show($"Replaced '{issue.FixTarget}' with '{issue.FixReplacement}'!", "Quick Fix Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RunLinterOnActiveCode();
                }
            }
        }

        private void btnRevertToPublished_Click(object sender, EventArgs e)
        {
            if (_activeResource == null) return;
            txtCodeEditor.Text = _activeResource.InitialContent ?? "";
            _activeResource.TextContent = _activeResource.InitialContent;
            UpdateDirtyBadge();
            MessageBox.Show("Working draft reverted to currently published Dataverse copy.", "Reverted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tsbNew_Click(object sender, EventArgs e)
        {
            if (_dataService == null) return;

            string prefix = "new_";
            if (cbSolutionFilter.SelectedItem is SolutionItem sol && !string.IsNullOrEmpty(sol.Prefix))
            {
                prefix = sol.Prefix;
            }

            using var dlg = new NewWebResourceDialog(_solutions, prefix);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                lblStatus.Text = $"Creating web resource '{dlg.ResultFullName}'...";

                WorkAsync(new WorkAsyncInfo
                {
                    Message = "Creating new web resource...",
                    Work = (worker, args) =>
                    {
                        args.Result = _dataService.CreateWebResource(
                            dlg.ResultFullName,
                            dlg.ResultDisplayName,
                            dlg.ResultDescription,
                            dlg.ResultTypeCode,
                            dlg.ResultBase64Content,
                            dlg.ResultSolutionUniqueName);
                    },
                    PostWorkCallBack = (args) =>
                    {
                        progressBar.Visible = false;
                        if (args.Error != null)
                        {
                            MessageBox.Show($"Failed to create web resource: {args.Error.Message}", "Create Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        Guid newId = (Guid)args.Result;
                        var newItem = new WebResourceItem
                        {
                            Id = newId,
                            Name = dlg.ResultFullName,
                            DisplayName = dlg.ResultDisplayName,
                            Description = dlg.ResultDescription,
                            TypeCode = dlg.ResultTypeCode,
                            IsManaged = false,
                            ModifiedOn = DateTime.Now
                        };
                        newItem.SetContentFromBase64(dlg.ResultBase64Content);

                        if (!string.IsNullOrEmpty(dlg.ResultSolutionUniqueName))
                        {
                            var targetSol = _solutions.FirstOrDefault(s => s.UniqueName.Equals(dlg.ResultSolutionUniqueName, StringComparison.OrdinalIgnoreCase));
                            if (targetSol != null)
                            {
                                newItem.SolutionIds.Add(targetSol.SolutionId);
                            }
                        }

                        _allResources.Add(newItem);
                        ApplyFiltersAndBuildTree();
                        LoadResourceIntoEditor(newItem);

                        MessageBox.Show($"Web resource '{newItem.Name}' created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                });
            }
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (_activeResource == null || _dataService == null) return;

            if (_activeResource.IsManaged)
            {
                MessageBox.Show("Managed web resources cannot be deleted directly.", "Managed Resource", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete web resource '{_activeResource.Name}' from Dataverse?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Deleting web resource...",
                Work = (worker, args) =>
                {
                    _dataService.DeleteWebResource(_activeResource.Id);
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to delete: {args.Error.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    _allResources.Remove(_activeResource);
                    _activeResource = null;
                    txtCodeEditor.Text = string.Empty;
                    ApplyFiltersAndBuildTree();
                    MessageBox.Show("Web resource deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });
        }

        private void btnBrowseLocalFolder_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog { Description = "Select Local Project Folder to Sync Web Resources" };
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtLocalFolderPath.Text = fbd.SelectedPath;
                btnScanSync_Click(sender, e);
            }
        }

        private void btnScanSync_Click(object sender, EventArgs e)
        {
            string folder = txtLocalFolderPath.Text.Trim();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Please select a valid local folder to scan.", "Select Folder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var resourcesToScan = _filteredResources.Count > 0 ? _filteredResources : _allResources;
            _currentSyncItems = _syncService.ScanLocalFolder(folder, resourcesToScan);
            dgvSync.DataSource = _currentSyncItems;
            lblStatus.Text = $"Folder scan complete: mapped {_currentSyncItems.Count} files.";
        }

        private void btnBatchUploadSync_Click(object sender, EventArgs e)
        {
            if (_dataService == null || _currentSyncItems.Count == 0) return;

            var modified = _currentSyncItems.Where(s => s.Status == SyncStatus.LocalModified && File.Exists(s.LocalFilePath)).ToList();
            if (modified.Count == 0)
            {
                MessageBox.Show("No locally modified files need uploading.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show($"Upload and publish {modified.Count} locally modified file(s) to Dataverse?", "Confirm Upload", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Uploading local files to Dataverse...",
                Work = (worker, args) =>
                {
                    worker.WorkerReportsProgress = true;
                    var updatedIds = new List<Guid>();
                    for (int i = 0; i < modified.Count; i++)
                    {
                        var m = modified[i];
                        if (worker.WorkerReportsProgress)
                        {
                            try { worker.ReportProgress((int)((i + 1) * 100.0 / modified.Count), $"Uploading {m.WebResourceName}..."); } catch {}
                        }

                        byte[] bytes = File.ReadAllBytes(m.LocalFilePath);
                        string b64 = Convert.ToBase64String(bytes);

                        var dvMatch = _allResources.FirstOrDefault(r => r.Name.Equals(m.WebResourceName, StringComparison.OrdinalIgnoreCase));
                        if (dvMatch != null)
                        {
                            _dataService.SaveWebResourceContent(dvMatch.Id, b64);
                            dvMatch.SetContentFromBase64(b64);
                            updatedIds.Add(dvMatch.Id);
                        }
                    }

                    if (updatedIds.Count > 0)
                    {
                        _dataService.PublishAll(updatedIds);
                    }
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Uploading...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Upload failed: {args.Error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    btnScanSync_Click(sender, e);
                    MessageBox.Show($"Uploaded and published {modified.Count} files successfully!", "Upload Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            });
        }

        private void btnBatchExportSync_Click(object sender, EventArgs e)
        {
            string targetFolder = txtLocalFolderPath.Text.Trim();
            if (string.IsNullOrEmpty(targetFolder) || !Directory.Exists(targetFolder))
            {
                using var fbd = new FolderBrowserDialog { Description = "Select Destination Folder to Export Web Resources" };
                if (fbd.ShowDialog() != DialogResult.OK) return;
                targetFolder = fbd.SelectedPath;
                txtLocalFolderPath.Text = targetFolder;
            }

            ExportResourcesToDisk(targetFolder);
        }

        private void tsbExportZip_Click(object sender, EventArgs e)
        {
            if (_dataService == null || _allResources.Count == 0) return;

            using var fbd = new FolderBrowserDialog { Description = "Select Destination Folder to Export Web Resources" };
            if (fbd.ShowDialog() != DialogResult.OK) return;
            ExportResourcesToDisk(fbd.SelectedPath);
        }

        private void ExportResourcesToDisk(string targetFolder)
        {
            if (_dataService == null) return;

            var listToExport = _filteredResources.Count > 0 ? _filteredResources : _allResources;
            if (listToExport.Count == 0)
            {
                MessageBox.Show("No web resources available to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = $"Exporting {listToExport.Count} web resources to disk...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Exporting web resources to disk...",
                Work = (worker, args) =>
                {
                    worker.WorkerReportsProgress = true;
                    _syncService.ExportWebResourcesToFolder(targetFolder, listToExport, _dataService, (pct, msg) =>
                    {
                        if (worker.WorkerReportsProgress)
                        {
                            try { worker.ReportProgress(pct, msg); } catch {}
                        }
                    });
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Exporting web resources...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Export failed: {args.Error.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (txtLocalFolderPath.Text.Trim().Equals(targetFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        btnScanSync_Click(this, EventArgs.Empty);
                    }

                    MessageBox.Show($"Successfully exported {listToExport.Count} web resources to:\n{targetFolder}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus.Text = $"Export complete: {listToExport.Count} resources written to disk.";
                }
            });
        }

        private void cbSolutionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBuildTree();
        }

        private void cbTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBuildTree();
        }

        private void chkCustomOnly_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBuildTree();
        }

        private void chkHideSystem_CheckedChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBuildTree();
        }

        private void txtSearchTree_TextChanged(object sender, EventArgs e)
        {
            ApplyFiltersAndBuildTree();
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            tvWebResources.ExpandAll();
        }

        private void btnCollapseAll_Click(object sender, EventArgs e)
        {
            tvWebResources.CollapseAll();
        }

        private void tabControlEditor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlEditor.SelectedTab == tabLinter && _activeResource != null && _activeResource.IsJavaScript)
            {
                RunLinterOnActiveCode();
            }
        }

        private void tsbLoad_Click(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void dgvLinter_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentIssues.Count) return;

            var issue = _currentIssues[e.RowIndex];
            if (dgvLinter.Columns[e.ColumnIndex].DataPropertyName == "Severity")
            {
                if (issue.Severity == "Critical" || issue.Severity == "Error")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.Font = new Font(dgvLinter.Font, FontStyle.Bold);
                }
                else if (issue.Severity == "Deprecation")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font(dgvLinter.Font, FontStyle.Bold);
                }
            }
        }

        private void dgvSync_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _currentSyncItems.Count) return;

            var item = _currentSyncItems[e.RowIndex];
            if (dgvSync.Columns[e.ColumnIndex].DataPropertyName == "StatusSummary")
            {
                if (item.Status == SyncStatus.LocalModified)
                {
                    e.CellStyle.BackColor = Color.FromArgb(236, 253, 245);
                    e.CellStyle.ForeColor = Color.FromArgb(4, 120, 87);
                    e.CellStyle.Font = new Font(dgvSync.Font, FontStyle.Bold);
                }
                else if (item.Status == SyncStatus.DataverseModified)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                }
                else if (item.Status == SyncStatus.LocalOnly)
                {
                    e.CellStyle.BackColor = Color.FromArgb(240, 249, 255);
                    e.CellStyle.ForeColor = Color.FromArgb(3, 105, 161);
                }
            }
        }

        private void SetupCodingAssist()
        {
            // 1. Categories
            cboAssistCategory.Items.Clear();
            foreach (var cat in _codingAssistService.GetCategories())
            {
                cboAssistCategory.Items.Add(cat);
            }
            if (cboAssistCategory.Items.Count > 0)
            {
                cboAssistCategory.SelectedIndex = 0;
            }

            // 2. Web API Operations
            cboAssistOperation.Items.Clear();
            cboAssistOperation.Items.Add("retrieveRecord (Single Record Async)");
            cboAssistOperation.Items.Add("retrieveMultipleRecords (OData Query / FetchXml)");
            cboAssistOperation.Items.Add("createRecord (With Lookups & Optionsets)");
            cboAssistOperation.Items.Add("updateRecord (Update Attributes & Clear Lookups)");
            cboAssistOperation.Items.Add("deleteRecord (With Confirmation)");
            cboAssistOperation.SelectedIndex = 0;

            // 3. Web API Filter Presets
            cboAssistFilterPreset.Items.Clear();
            cboAssistFilterPreset.Items.Add("statecode eq 0 (Active Records)");
            cboAssistFilterPreset.Items.Add("statecode eq 1 (Inactive Records)");
            cboAssistFilterPreset.Items.Add("createdon ge 2026-01-01 (Created this Year)");
            cboAssistFilterPreset.Items.Add("statuscode eq 1 (Default Status)");
            cboAssistFilterPreset.Items.Add("donotbulkemail eq false");
            cboAssistFilterPreset.SelectedIndex = 0;

            // 4. Dataverse Entity list (Populate common + loaded)
            PopulateAssistEntities();

            // 5. Setup Quick Snippets Menu in Editor Sub-toolbar
            SetupQuickSnippetsMenu();
        }

        private void PopulateAssistEntities()
        {
            var entities = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "account", "contact", "lead", "opportunity", "incident", "quote",
                "salesorder", "invoice", "product", "systemuser", "task", "phonecall",
                "email", "appointment", "queue", "team", "businessunit", "annotation"
            };

            cboAssistEntity.Items.Clear();
            foreach (var ent in entities.OrderBy(x => x))
            {
                cboAssistEntity.Items.Add(ent);
            }
            cboAssistEntity.SelectedIndex = 0;
        }

        private void SetupQuickSnippetsMenu()
        {
            cmsQuickSnippets.Items.Clear();

            AddQuickSnippetItem("Form OnLoad Handler (Modern ES6)", "form_onload");
            AddQuickSnippetItem("Field OnChange Handler with Dirty Check", "field_onchange");
            AddQuickSnippetItem("Form OnSave Handler with preventDefault", "form_onsave");
            AddQuickSnippetItem("Command Bar / Ribbon Action Rule", "ribbon_enable_rule");

            cmsQuickSnippets.Items.Add(new ToolStripSeparator());

            AddQuickSnippetItem("Xrm.WebApi.retrieveRecord", "webapi_retrieve_record");
            AddQuickSnippetItem("Xrm.WebApi.retrieveMultipleRecords", "webapi_retrieve_multiple");
            AddQuickSnippetItem("Xrm.WebApi.createRecord (Lookups & Payload)", "webapi_create_record");
            AddQuickSnippetItem("Xrm.WebApi.updateRecord", "webapi_update_record");
            AddQuickSnippetItem("Xrm.WebApi.deleteRecord", "webapi_delete_record");

            cmsQuickSnippets.Items.Add(new ToolStripSeparator());

            AddQuickSnippetItem("Xrm.Navigation Dialogs (Alert & Confirm)", "nav_dialogs");
            AddQuickSnippetItem("Xrm.Navigation.openForm (Main / Quick Create)", "nav_openform");
            AddQuickSnippetItem("Check Current User Security Roles", "user_security_role_check");
            AddQuickSnippetItem("HTML Web Resource -> D365 Context Bridge", "html_d365_bridge");

            cmsQuickSnippets.Items.Add(new ToolStripSeparator());

            var mnuModernize = new ToolStripMenuItem("⚡ Modernize Xrm.Page to formContext");
            mnuModernize.Click += (s, e) => ModernizeActiveScript();
            cmsQuickSnippets.Items.Add(mnuModernize);

            var mnuTryCatch = new ToolStripMenuItem("🛡 Wrap Selection in Error Boundary (Try-Catch)");
            mnuTryCatch.Click += (s, e) => WrapSelectionInErrorBoundary();
            cmsQuickSnippets.Items.Add(mnuTryCatch);

            cmsQuickSnippets.Items.Add(new ToolStripSeparator());

            var mnuOpenStudio = new ToolStripMenuItem("✨ Open Coding Assist Studio Tab...");
            mnuOpenStudio.Font = new Font(cmsQuickSnippets.Font, FontStyle.Bold);
            mnuOpenStudio.Click += (s, e) => { tabControlEditor.SelectedTab = tabAssist; };
            cmsQuickSnippets.Items.Add(mnuOpenStudio);
        }

        private void AddQuickSnippetItem(string text, string snippetId)
        {
            var item = new ToolStripMenuItem(text);
            item.Click += (s, e) =>
            {
                var snippet = _codingAssistService.Snippets.FirstOrDefault(x => x.Id == snippetId);
                if (snippet != null)
                {
                    InsertCodeIntoActiveEditor(snippet.Code);
                }
            };
            cmsQuickSnippets.Items.Add(item);
        }

        private void cboAssistCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = cboAssistCategory.SelectedItem?.ToString() ?? "All Categories";
            var snippets = _codingAssistService.FilterSnippets(category, "");

            cboAssistSnippet.Items.Clear();
            foreach (var snip in snippets)
            {
                cboAssistSnippet.Items.Add(snip);
            }

            if (cboAssistSnippet.Items.Count > 0)
            {
                cboAssistSnippet.SelectedIndex = 0;
            }
            else
            {
                txtSnippetPreview.Text = "";
                lblSnippetTitle.Text = "No snippets found";
                txtSnippetDesc.Text = "";
            }
        }

        private void cboAssistSnippet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboAssistSnippet.SelectedItem is CodeSnippetItem snippet)
            {
                lblSnippetTitle.Text = snippet.Title;
                txtSnippetDesc.Text = $"{snippet.Description}\r\n\r\nTags: {snippet.Tags}";
                txtSnippetPreview.Text = snippet.Code;
                lnkSnippetDoc.Text = string.IsNullOrEmpty(snippet.DocumentationUrl) 
                    ? "📖 Microsoft Client API Documentation" 
                    : $"📖 Official Microsoft Docs: {snippet.Title} ↗";
                lnkSnippetDoc.Tag = snippet.DocumentationUrl;
            }
        }

        private void btnInsertSnippet_Click(object sender, EventArgs e)
        {
            string codeToInsert = txtSnippetPreview.Text;
            if (string.IsNullOrWhiteSpace(codeToInsert))
            {
                MessageBox.Show("Please select a snippet or generate Web API code first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            InsertCodeIntoActiveEditor(codeToInsert);
        }

        private void InsertCodeIntoActiveEditor(string codeToInsert)
        {
            if (_activeResource == null && _allResources.Count > 0)
            {
                // Find first script or html web resource
                var firstEditable = _allResources.FirstOrDefault(r => r.IsJavaScript || r.IsHtml);
                if (firstEditable != null)
                {
                    LoadResourceIntoEditor(firstEditable);
                }
            }

            if (_activeResource == null)
            {
                MessageBox.Show("Please select or load a Web Resource first to insert code.", "No Active Web Resource", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            tabControlEditor.SelectedTab = tabCodeEditor;

            if (txtCodeEditor.SelectionLength > 0)
            {
                txtCodeEditor.SelectedText = codeToInsert;
            }
            else
            {
                int cursor = txtCodeEditor.SelectionStart;
                if (cursor < 0) cursor = txtCodeEditor.Text.Length;

                if (cursor > 0 && !txtCodeEditor.Text.EndsWith("\n") && !codeToInsert.StartsWith("\n"))
                {
                    codeToInsert = "\r\n" + codeToInsert;
                }

                txtCodeEditor.SelectedText = codeToInsert;
            }

            txtCodeEditor.Focus();
            UpdateDirtyBadge();
            lblStatus.Text = "Snippet successfully inserted into active script.";
        }

        private void btnCopySnippet_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSnippetPreview.Text))
            {
                Clipboard.SetText(txtSnippetPreview.Text);
                MessageBox.Show("Snippet code copied to clipboard!", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnModernizeActive_Click(object sender, EventArgs e)
        {
            ModernizeActiveScript();
        }

        private void ModernizeActiveScript()
        {
            if (_activeResource == null || string.IsNullOrEmpty(txtCodeEditor.Text))
            {
                MessageBox.Show("No active script loaded in editor to modernize.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string original = txtCodeEditor.Text;
            string modernized = _codingAssistService.ModernizeLegacyXrmPage(original, out int count);

            if (count > 0)
            {
                txtCodeEditor.Text = modernized;
                UpdateDirtyBadge();
                tabControlEditor.SelectedTab = tabCodeEditor;
                MessageBox.Show($"Modernization complete!\r\n\r\nConverted {count} legacy 'Xrm.Page' reference(s) to modern 'formContext'.", "Modernization Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblStatus.Text = $"Modernized {count} Xrm.Page references.";
            }
            else
            {
                MessageBox.Show("Active script does not contain any legacy 'Xrm.Page' references. Already modern!", "Clean Code", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnWrapTryCatchInAssist_Click(object sender, EventArgs e)
        {
            WrapSelectionInErrorBoundary();
        }

        private void WrapSelectionInErrorBoundary()
        {
            if (_activeResource == null || string.IsNullOrEmpty(txtCodeEditor.Text))
            {
                MessageBox.Show("No active script loaded in editor.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selected = txtCodeEditor.SelectedText;
            if (!string.IsNullOrWhiteSpace(selected))
            {
                txtCodeEditor.SelectedText = _codingAssistService.WrapWithTryCatch(selected, _activeResource.FileName);
            }
            else
            {
                txtCodeEditor.Text = _codingAssistService.WrapWithTryCatch(txtCodeEditor.Text, _activeResource.FileName);
            }

            tabControlEditor.SelectedTab = tabCodeEditor;
            UpdateDirtyBadge();
            lblStatus.Text = "Wrapped script in D365 Error Boundary.";
            MessageBox.Show("Successfully wrapped code in robust Dynamics 365 Error Boundary with Xrm.Navigation.openAlertDialog fallback.", "Error Boundary Applied", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGenerateWebApi_Click(object sender, EventArgs e)
        {
            string opText = cboAssistOperation.SelectedItem?.ToString() ?? "retrieveRecord";
            string op = "retrieverecord";
            if (opText.StartsWith("retrieveMultiple", StringComparison.OrdinalIgnoreCase)) op = "retrievemultiple";
            else if (opText.StartsWith("createRecord", StringComparison.OrdinalIgnoreCase)) op = "createrecord";
            else if (opText.StartsWith("updateRecord", StringComparison.OrdinalIgnoreCase)) op = "updaterecord";
            else if (opText.StartsWith("deleteRecord", StringComparison.OrdinalIgnoreCase)) op = "deleterecord";

            string entity = cboAssistEntity.Text.Trim();
            if (string.IsNullOrEmpty(entity)) entity = "account";

            string cols = txtAssistColumns.Text.Trim();
            string filter = cboAssistFilterPreset.Text.Trim();
            int bracketIdx = filter.IndexOf('(');
            if (bracketIdx > 0)
            {
                filter = filter.Substring(0, bracketIdx).Trim();
            }

            string generated = _codingAssistService.GenerateWebApiCall(op, entity, cols, filter);
            txtSnippetPreview.Text = generated;
            lblSnippetTitle.Text = $"Generated Web API: {op} on '{entity}'";
            txtSnippetDesc.Text = $"Custom generated asynchronous Dataverse Web API call for entity '{entity}'. Ready to insert or copy.";
            lnkSnippetDoc.Text = "📖 Microsoft Dataverse Web API Client Reference ↗";
            lnkSnippetDoc.Tag = "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/xrm-webapi";
        }

        private void lnkSnippetDoc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = lnkSnippetDoc.Tag?.ToString() ?? "https://learn.microsoft.com/power-apps/developer/model-driven-apps/clientapi/reference/";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch {}
        }

        private void tsbCodingAssist_Click(object sender, EventArgs e)
        {
            tabControlEditor.SelectedTab = tabAssist;
        }

        private void btnQuickAssist_Click(object sender, EventArgs e)
        {
            tabControlEditor.SelectedTab = tabAssist;
        }

        private void btnQuickSnippets_Click(object sender, EventArgs e)
        {
            cmsQuickSnippets.Show(btnQuickSnippets, 0, btnQuickSnippets.Height);
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenLinkedInPage();
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenSponsorPage();
        }
    }
}
