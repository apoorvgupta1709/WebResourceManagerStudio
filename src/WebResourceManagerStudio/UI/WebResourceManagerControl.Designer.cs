namespace WebResourceManagerStudio.UI
{
    partial class WebResourceManagerControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.tsbLoad = new System.Windows.Forms.ToolStripButton();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.tsbPublish = new System.Windows.Forms.ToolStripButton();
            this.tsbPublishAll = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbBeautify = new System.Windows.Forms.ToolStripButton();
            this.tsbCompress = new System.Windows.Forms.ToolStripButton();
            this.tsbTogglePreview = new System.Windows.Forms.ToolStripButton();
            this.tsbRunLinter = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbExportZip = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tsbLinkedIn = new System.Windows.Forms.ToolStripButton();
            this.tsbSponsor = new System.Windows.Forms.ToolStripButton();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.lblSolution = new System.Windows.Forms.Label();
            this.cbSolutionFilter = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cbTypeFilter = new System.Windows.Forms.ComboBox();
            this.chkCustomOnly = new System.Windows.Forms.CheckBox();
            this.chkHideSystem = new System.Windows.Forms.CheckBox();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.pnlCardTotal = new System.Windows.Forms.Panel();
            this.lblCardTotalVal = new System.Windows.Forms.Label();
            this.lblCardTotalTitle = new System.Windows.Forms.Label();
            this.pnlCardSolution = new System.Windows.Forms.Panel();
            this.lblCardSolutionVal = new System.Windows.Forms.Label();
            this.lblCardSolutionTitle = new System.Windows.Forms.Label();
            this.pnlCardDirty = new System.Windows.Forms.Panel();
            this.lblCardDirtyVal = new System.Windows.Forms.Label();
            this.lblCardDirtyTitle = new System.Windows.Forms.Label();
            this.pnlCardLinter = new System.Windows.Forms.Panel();
            this.lblCardLinterVal = new System.Windows.Forms.Label();
            this.lblCardLinterTitle = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.pnlTreeContainer = new System.Windows.Forms.Panel();
            this.tvWebResources = new System.Windows.Forms.TreeView();
            this.pnlTreeHeader = new System.Windows.Forms.Panel();
            this.txtSearchTree = new System.Windows.Forms.TextBox();
            this.lblSearchTree = new System.Windows.Forms.Label();
            this.btnExpandAll = new System.Windows.Forms.Button();
            this.btnCollapseAll = new System.Windows.Forms.Button();
            this.tabControlEditor = new System.Windows.Forms.TabControl();
            this.tabCodeEditor = new System.Windows.Forms.TabPage();
            this.splitEditorPreview = new System.Windows.Forms.SplitContainer();
            this.pnlEditorLeft = new System.Windows.Forms.Panel();
            this.txtCodeEditor = new System.Windows.Forms.RichTextBox();
            this.txtLineNumbers = new System.Windows.Forms.RichTextBox();
            this.pnlEditorSubToolbar = new System.Windows.Forms.Panel();
            this.lblActiveFilePath = new System.Windows.Forms.Label();
            this.lblActiveFileMeta = new System.Windows.Forms.Label();
            this.pnlPreviewRight = new System.Windows.Forms.Panel();
            this.picImagePreview = new System.Windows.Forms.PictureBox();
            this.wbHtmlPreview = new System.Windows.Forms.WebBrowser();
            this.lblPreviewHeader = new System.Windows.Forms.Label();
            this.tabDiff = new System.Windows.Forms.TabPage();
            this.splitDiff = new System.Windows.Forms.SplitContainer();
            this.txtDiffPublished = new System.Windows.Forms.RichTextBox();
            this.lblDiffPublishedTitle = new System.Windows.Forms.Label();
            this.txtDiffWorking = new System.Windows.Forms.RichTextBox();
            this.lblDiffWorkingTitle = new System.Windows.Forms.Label();
            this.pnlDiffTop = new System.Windows.Forms.Panel();
            this.btnRevertToPublished = new System.Windows.Forms.Button();
            this.lblDiffSummary = new System.Windows.Forms.Label();
            this.tabLinter = new System.Windows.Forms.TabPage();
            this.dgvLinter = new System.Windows.Forms.DataGridView();
            this.pnlLinterTop = new System.Windows.Forms.Panel();
            this.btnScanAllSolution = new System.Windows.Forms.Button();
            this.btnApplyQuickFix = new System.Windows.Forms.Button();
            this.lblLinterSummary = new System.Windows.Forms.Label();
            this.tabSync = new System.Windows.Forms.TabPage();
            this.dgvSync = new System.Windows.Forms.DataGridView();
            this.pnlSyncTop = new System.Windows.Forms.Panel();
            this.lblLocalFolder = new System.Windows.Forms.Label();
            this.txtLocalFolderPath = new System.Windows.Forms.TextBox();
            this.btnBrowseLocalFolder = new System.Windows.Forms.Button();
            this.btnScanSync = new System.Windows.Forms.Button();
            this.btnBatchUploadSync = new System.Windows.Forms.Button();
            this.btnBatchExportSync = new System.Windows.Forms.Button();
            this.tsbCodingAssist = new System.Windows.Forms.ToolStripButton();
            this.btnQuickSnippets = new System.Windows.Forms.Button();
            this.btnQuickAssist = new System.Windows.Forms.Button();
            this.cmsQuickSnippets = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tabAssist = new System.Windows.Forms.TabPage();
            this.pnlAssistTop = new System.Windows.Forms.Panel();
            this.lblAssistCategory = new System.Windows.Forms.Label();
            this.cboAssistCategory = new System.Windows.Forms.ComboBox();
            this.lblAssistSnippet = new System.Windows.Forms.Label();
            this.cboAssistSnippet = new System.Windows.Forms.ComboBox();
            this.btnInsertSnippet = new System.Windows.Forms.Button();
            this.btnCopySnippet = new System.Windows.Forms.Button();
            this.btnModernizeActive = new System.Windows.Forms.Button();
            this.splitAssist = new System.Windows.Forms.SplitContainer();
            this.grpSnippetMeta = new System.Windows.Forms.GroupBox();
            this.lblSnippetTitle = new System.Windows.Forms.Label();
            this.txtSnippetDesc = new System.Windows.Forms.TextBox();
            this.lnkSnippetDoc = new System.Windows.Forms.LinkLabel();
            this.grpWebApiGenerator = new System.Windows.Forms.GroupBox();
            this.lblAssistEntity = new System.Windows.Forms.Label();
            this.cboAssistEntity = new System.Windows.Forms.ComboBox();
            this.lblAssistOperation = new System.Windows.Forms.Label();
            this.cboAssistOperation = new System.Windows.Forms.ComboBox();
            this.lblAssistColumns = new System.Windows.Forms.Label();
            this.txtAssistColumns = new System.Windows.Forms.TextBox();
            this.lblAssistFilter = new System.Windows.Forms.Label();
            this.cboAssistFilterPreset = new System.Windows.Forms.ComboBox();
            this.btnGenerateWebApi = new System.Windows.Forms.Button();
            this.btnWrapTryCatchInAssist = new System.Windows.Forms.Button();
            this.pnlSnippetPreviewHeader = new System.Windows.Forms.Panel();
            this.lblAssistPreviewTitle = new System.Windows.Forms.Label();
            this.txtSnippetPreview = new System.Windows.Forms.RichTextBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripMain.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlCardTotal.SuspendLayout();
            this.pnlCardSolution.SuspendLayout();
            this.pnlCardDirty.SuspendLayout();
            this.pnlCardLinter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.pnlTreeContainer.SuspendLayout();
            this.pnlTreeHeader.SuspendLayout();
            this.tabControlEditor.SuspendLayout();
            this.tabCodeEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitEditorPreview)).BeginInit();
            this.splitEditorPreview.Panel1.SuspendLayout();
            this.splitEditorPreview.Panel2.SuspendLayout();
            this.splitEditorPreview.SuspendLayout();
            this.pnlEditorLeft.SuspendLayout();
            this.pnlEditorSubToolbar.SuspendLayout();
            this.pnlPreviewRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagePreview)).BeginInit();
            this.tabDiff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDiff)).BeginInit();
            this.splitDiff.Panel1.SuspendLayout();
            this.splitDiff.Panel2.SuspendLayout();
            this.splitDiff.SuspendLayout();
            this.pnlDiffTop.SuspendLayout();
            this.tabLinter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinter)).BeginInit();
            this.pnlLinterTop.SuspendLayout();
            this.tabSync.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSync)).BeginInit();
            this.pnlSyncTop.SuspendLayout();
            this.tabAssist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAssist)).BeginInit();
            this.splitAssist.Panel1.SuspendLayout();
            this.splitAssist.Panel2.SuspendLayout();
            this.splitAssist.SuspendLayout();
            this.pnlAssistTop.SuspendLayout();
            this.grpSnippetMeta.SuspendLayout();
            this.grpWebApiGenerator.SuspendLayout();
            this.pnlSnippetPreviewHeader.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripMain
            // 
            this.toolStripMain.BackColor = System.Drawing.Color.White;
            this.toolStripMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbLoad,
            this.tsbNew,
            this.tsbSave,
            this.tsbPublish,
            this.tsbPublishAll,
            this.toolStripSeparator1,
            this.tsbBeautify,
            this.tsbCompress,
            this.tsbTogglePreview,
            this.tsbRunLinter,
            this.tsbCodingAssist,
            this.toolStripSeparator2,
            this.tsbDelete,
            this.tsbExportZip,
            this.tsbClose,
            this.tsbLinkedIn,
            this.tsbSponsor});
            this.toolStripMain.Location = new System.Drawing.Point(0, 0);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStripMain.Size = new System.Drawing.Size(1260, 35);
            this.toolStripMain.TabIndex = 0;
            // 
            // tsbLoad
            // 
            this.tsbLoad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(116)))), ((int)(((byte)(144)))));
            this.tsbLoad.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbLoad.Name = "tsbLoad";
            this.tsbLoad.Size = new System.Drawing.Size(158, 24);
            this.tsbLoad.Text = "⟳ Load";
            this.tsbLoad.Click += new System.EventHandler(this.tsbLoad_Click);
            // 
            // tsbNew
            // 
            this.tsbNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Size = new System.Drawing.Size(68, 24);
            this.tsbNew.Text = "+ New";
            this.tsbNew.Click += new System.EventHandler(this.tsbNew_Click);
            // 
            // tsbSave
            // 
            this.tsbSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Size = new System.Drawing.Size(107, 24);
            this.tsbSave.Text = "💾 Save";
            this.tsbSave.Click += new System.EventHandler(this.tsbSave_Click);
            // 
            // tsbPublish
            // 
            this.tsbPublish.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbPublish.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.tsbPublish.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPublish.Name = "tsbPublish";
            this.tsbPublish.Size = new System.Drawing.Size(144, 24);
            this.tsbPublish.Text = "🚀 Publish";
            this.tsbPublish.Click += new System.EventHandler(this.tsbPublish_Click);
            // 
            // tsbPublishAll
            // 
            this.tsbPublishAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbPublishAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.tsbPublishAll.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbPublishAll.Name = "tsbPublishAll";
            this.tsbPublishAll.Size = new System.Drawing.Size(175, 24);
            this.tsbPublishAll.Text = "⚡ Save & Publish";
            this.tsbPublishAll.Click += new System.EventHandler(this.tsbPublishAll_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbBeautify
            // 
            this.tsbBeautify.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbBeautify.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbBeautify.Name = "tsbBeautify";
            this.tsbBeautify.Size = new System.Drawing.Size(89, 24);
            this.tsbBeautify.Text = "✨ Beautify";
            this.tsbBeautify.Click += new System.EventHandler(this.tsbBeautify_Click);
            // 
            // tsbCompress
            // 
            this.tsbCompress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbCompress.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCompress.Name = "tsbCompress";
            this.tsbCompress.Size = new System.Drawing.Size(94, 24);
            this.tsbCompress.Text = "🗜 Minify";
            this.tsbCompress.Click += new System.EventHandler(this.tsbCompress_Click);
            // 
            // tsbTogglePreview
            // 
            this.tsbTogglePreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbTogglePreview.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbTogglePreview.Name = "tsbTogglePreview";
            this.tsbTogglePreview.Size = new System.Drawing.Size(125, 24);
            this.tsbTogglePreview.Text = "👁 Preview";
            this.tsbTogglePreview.Click += new System.EventHandler(this.tsbTogglePreview_Click);
            // 
            // tsbRunLinter
            // 
            this.tsbRunLinter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbRunLinter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.tsbRunLinter.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbRunLinter.Name = "tsbRunLinter";
            this.tsbRunLinter.Size = new System.Drawing.Size(130, 24);
            this.tsbRunLinter.Text = "🛡 Linter";
            this.tsbRunLinter.Click += new System.EventHandler(this.tsbRunLinter_Click);
            // 
            // tsbCodingAssist
            // 
            this.tsbCodingAssist.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbCodingAssist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.tsbCodingAssist.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbCodingAssist.Name = "tsbCodingAssist";
            this.tsbCodingAssist.Size = new System.Drawing.Size(140, 24);
            this.tsbCodingAssist.Text = "✨ Code Assist";
            this.tsbCodingAssist.Click += new System.EventHandler(this.tsbCodingAssist_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbDelete
            // 
            this.tsbDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsbDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbDelete.Name = "tsbDelete";
            this.tsbDelete.Size = new System.Drawing.Size(77, 24);
            this.tsbDelete.Text = "🗑 Delete";
            this.tsbDelete.Click += new System.EventHandler(this.tsbDelete_Click);
            // 
            // tsbExportZip
            // 
            this.tsbExportZip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsbExportZip.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbExportZip.Name = "tsbExportZip";
            this.tsbExportZip.Size = new System.Drawing.Size(95, 24);
            this.tsbExportZip.Text = "📦 Export";
            this.tsbExportZip.Click += new System.EventHandler(this.tsbExportZip_Click);
            // 
            // tsbClose
            // 
            this.tsbClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.tsbClose.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never;
            this.tsbClose.Size = new System.Drawing.Size(63, 24);
            this.tsbClose.Text = "✕ Close";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // tsbLinkedIn
            // 
            this.tsbLinkedIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbLinkedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(102)))), ((int)(((byte)(194)))));
            this.tsbLinkedIn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbLinkedIn.Name = "tsbLinkedIn";
            this.tsbLinkedIn.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never;
            this.tsbLinkedIn.Size = new System.Drawing.Size(93, 24);
            this.tsbLinkedIn.Text = "🔗 LinkedIn";
            this.tsbLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.tsbLinkedIn.Click += new System.EventHandler(this.tsbLinkedIn_Click);
            // 
            // tsbSponsor
            // 
            this.tsbSponsor.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbSponsor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(39)))), ((int)(((byte)(119)))));
            this.tsbSponsor.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSponsor.Name = "tsbSponsor";
            this.tsbSponsor.Overflow = System.Windows.Forms.ToolStripItemOverflow.Never;
            this.tsbSponsor.Size = new System.Drawing.Size(127, 24);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.Click += new System.EventHandler(this.tsbSponsor_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.pnlCards);
            this.pnlTop.Controls.Add(this.pnlFilterBar);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 35);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1260, 125);
            this.pnlTop.TabIndex = 1;
            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlFilterBar.Controls.Add(this.chkHideSystem);
            this.pnlFilterBar.Controls.Add(this.chkCustomOnly);
            this.pnlFilterBar.Controls.Add(this.cbTypeFilter);
            this.pnlFilterBar.Controls.Add(this.lblType);
            this.pnlFilterBar.Controls.Add(this.cbSolutionFilter);
            this.pnlFilterBar.Controls.Add(this.lblSolution);
            this.pnlFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBar.Location = new System.Drawing.Point(0, 0);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Size = new System.Drawing.Size(1260, 42);
            this.pnlFilterBar.TabIndex = 0;
            // 
            // lblSolution
            // 
            this.lblSolution.AutoSize = true;
            this.lblSolution.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSolution.Location = new System.Drawing.Point(12, 11);
            this.lblSolution.Name = "lblSolution";
            this.lblSolution.Size = new System.Drawing.Size(120, 20);
            this.lblSolution.TabIndex = 0;
            this.lblSolution.Text = "Target Solution:";
            // 
            // cbSolutionFilter
            // 
            this.cbSolutionFilter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbSolutionFilter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbSolutionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSolutionFilter.Location = new System.Drawing.Point(135, 7);
            this.cbSolutionFilter.Name = "cbSolutionFilter";
            this.cbSolutionFilter.Size = new System.Drawing.Size(280, 28);
            this.cbSolutionFilter.TabIndex = 1;
            this.cbSolutionFilter.SelectedIndexChanged += new System.EventHandler(this.cbSolutionFilter_SelectedIndexChanged);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblType.Location = new System.Drawing.Point(430, 11);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(46, 20);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type:";
            // 
            // cbTypeFilter
            // 
            this.cbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTypeFilter.Items.AddRange(new object[] {
            "All Types (100%)",
            "JavaScript (*.js)",
            "HTML Webpage (*.html)",
            "CSS Style Sheet (*.css)",
            "SVG Vector (*.svg)",
            "Images (*.png, *.jpg)",
            "XML / JSON (*.xml, *.json)",
            "RESX Resource (*.resx)"});
            this.cbTypeFilter.Location = new System.Drawing.Point(482, 7);
            this.cbTypeFilter.Name = "cbTypeFilter";
            this.cbTypeFilter.Size = new System.Drawing.Size(210, 28);
            this.cbTypeFilter.TabIndex = 3;
            this.cbTypeFilter.SelectedIndexChanged += new System.EventHandler(this.cbTypeFilter_SelectedIndexChanged);
            // 
            // chkCustomOnly
            // 
            this.chkCustomOnly.AutoSize = true;
            this.chkCustomOnly.Checked = true;
            this.chkCustomOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCustomOnly.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkCustomOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.chkCustomOnly.Location = new System.Drawing.Point(710, 9);
            this.chkCustomOnly.Name = "chkCustomOnly";
            this.chkCustomOnly.Size = new System.Drawing.Size(235, 24);
            this.chkCustomOnly.TabIndex = 4;
            this.chkCustomOnly.Text = "Custom Only (Exclude Managed)";
            this.chkCustomOnly.UseVisualStyleBackColor = true;
            this.chkCustomOnly.CheckedChanged += new System.EventHandler(this.chkCustomOnly_CheckedChanged);
            // 
            // chkHideSystem
            // 
            this.chkHideSystem.AutoSize = true;
            this.chkHideSystem.Checked = true;
            this.chkHideSystem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHideSystem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkHideSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.chkHideSystem.Location = new System.Drawing.Point(960, 9);
            this.chkHideSystem.Name = "chkHideSystem";
            this.chkHideSystem.Size = new System.Drawing.Size(230, 24);
            this.chkHideSystem.TabIndex = 5;
            this.chkHideSystem.Text = "Hide System Libraries";
            this.chkHideSystem.UseVisualStyleBackColor = true;
            this.chkHideSystem.CheckedChanged += new System.EventHandler(this.chkHideSystem_CheckedChanged);
            // 
            // pnlCards
            // 
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCards.Controls.Add(this.pnlCardLinter);
            this.pnlCards.Controls.Add(this.pnlCardDirty);
            this.pnlCards.Controls.Add(this.pnlCardSolution);
            this.pnlCards.Controls.Add(this.pnlCardTotal);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCards.Location = new System.Drawing.Point(0, 42);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.pnlCards.Size = new System.Drawing.Size(1260, 83);
            this.pnlCards.TabIndex = 1;
            // 
            // pnlCardTotal
            // 
            this.pnlCardTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            this.pnlCardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardTotal.Controls.Add(this.lblCardTotalVal);
            this.pnlCardTotal.Controls.Add(this.lblCardTotalTitle);
            this.pnlCardTotal.Location = new System.Drawing.Point(12, 6);
            this.pnlCardTotal.Name = "pnlCardTotal";
            this.pnlCardTotal.Size = new System.Drawing.Size(220, 70);
            this.pnlCardTotal.TabIndex = 0;
            // 
            // lblCardTotalVal
            // 
            this.lblCardTotalVal.AutoSize = true;
            this.lblCardTotalVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(105)))), ((int)(((byte)(161)))));
            this.lblCardTotalVal.Location = new System.Drawing.Point(10, 28);
            this.lblCardTotalVal.Name = "lblCardTotalVal";
            this.lblCardTotalVal.Size = new System.Drawing.Size(137, 31);
            this.lblCardTotalVal.TabIndex = 1;
            this.lblCardTotalVal.Text = "0 Resources";
            // 
            // lblCardTotalTitle
            // 
            this.lblCardTotalTitle.AutoSize = true;
            this.lblCardTotalTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardTotalTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardTotalTitle.Name = "lblCardTotalTitle";
            this.lblCardTotalTitle.Size = new System.Drawing.Size(117, 17);
            this.lblCardTotalTitle.TabIndex = 0;
            this.lblCardTotalTitle.Text = "TOTAL RESOURCES";
            // 
            // pnlCardSolution
            // 
            this.pnlCardSolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.pnlCardSolution.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardSolution.Controls.Add(this.lblCardSolutionVal);
            this.pnlCardSolution.Controls.Add(this.lblCardSolutionTitle);
            this.pnlCardSolution.Location = new System.Drawing.Point(240, 6);
            this.pnlCardSolution.Name = "pnlCardSolution";
            this.pnlCardSolution.Size = new System.Drawing.Size(240, 70);
            this.pnlCardSolution.TabIndex = 1;
            // 
            // lblCardSolutionVal
            // 
            this.lblCardSolutionVal.AutoEllipsis = true;
            this.lblCardSolutionVal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCardSolutionVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.lblCardSolutionVal.Location = new System.Drawing.Point(10, 28);
            this.lblCardSolutionVal.Name = "lblCardSolutionVal";
            this.lblCardSolutionVal.Size = new System.Drawing.Size(220, 31);
            this.lblCardSolutionVal.TabIndex = 1;
            this.lblCardSolutionVal.Text = "All Solutions";
            // 
            // lblCardSolutionTitle
            // 
            this.lblCardSolutionTitle.AutoSize = true;
            this.lblCardSolutionTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCardSolutionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardSolutionTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardSolutionTitle.Name = "lblCardSolutionTitle";
            this.lblCardSolutionTitle.Size = new System.Drawing.Size(107, 17);
            this.lblCardSolutionTitle.TabIndex = 0;
            this.lblCardSolutionTitle.Text = "ACTIVE CONTEXT";
            // 
            // pnlCardDirty
            // 
            this.pnlCardDirty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.pnlCardDirty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDirty.Controls.Add(this.lblCardDirtyVal);
            this.pnlCardDirty.Controls.Add(this.lblCardDirtyTitle);
            this.pnlCardDirty.Location = new System.Drawing.Point(488, 6);
            this.pnlCardDirty.Name = "pnlCardDirty";
            this.pnlCardDirty.Size = new System.Drawing.Size(190, 70);
            this.pnlCardDirty.TabIndex = 2;
            // 
            // lblCardDirtyVal
            // 
            this.lblCardDirtyVal.AutoSize = true;
            this.lblCardDirtyVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblCardDirtyVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblCardDirtyVal.Location = new System.Drawing.Point(10, 28);
            this.lblCardDirtyVal.Name = "lblCardDirtyVal";
            this.lblCardDirtyVal.Size = new System.Drawing.Size(117, 31);
            this.lblCardDirtyVal.TabIndex = 1;
            this.lblCardDirtyVal.Text = "0 Pending";
            // 
            // lblCardDirtyTitle
            // 
            this.lblCardDirtyTitle.AutoSize = true;
            this.lblCardDirtyTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCardDirtyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardDirtyTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardDirtyTitle.Name = "lblCardDirtyTitle";
            this.lblCardDirtyTitle.Size = new System.Drawing.Size(109, 17);
            this.lblCardDirtyTitle.TabIndex = 0;
            this.lblCardDirtyTitle.Text = "UNSAVED EDITS";
            // 
            // pnlCardLinter
            // 
            this.pnlCardLinter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.pnlCardLinter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardLinter.Controls.Add(this.lblCardLinterVal);
            this.pnlCardLinter.Controls.Add(this.lblCardLinterTitle);
            this.pnlCardLinter.Location = new System.Drawing.Point(686, 6);
            this.pnlCardLinter.Name = "pnlCardLinter";
            this.pnlCardLinter.Size = new System.Drawing.Size(200, 70);
            this.pnlCardLinter.TabIndex = 3;
            // 
            // lblCardLinterVal
            // 
            this.lblCardLinterVal.AutoSize = true;
            this.lblCardLinterVal.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblCardLinterVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.lblCardLinterVal.Location = new System.Drawing.Point(10, 28);
            this.lblCardLinterVal.Name = "lblCardLinterVal";
            this.lblCardLinterVal.Size = new System.Drawing.Size(108, 31);
            this.lblCardLinterVal.TabIndex = 1;
            this.lblCardLinterVal.Text = "0 Warnings";
            // 
            // lblCardLinterTitle
            // 
            this.lblCardLinterTitle.AutoSize = true;
            this.lblCardLinterTitle.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblCardLinterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCardLinterTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCardLinterTitle.Name = "lblCardLinterTitle";
            this.lblCardLinterTitle.Size = new System.Drawing.Size(104, 17);
            this.lblCardLinterTitle.TabIndex = 0;
            this.lblCardLinterTitle.Text = "D365 LINTER";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 160);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.pnlTreeContainer);
            this.splitMain.Panel1MinSize = 250;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.tabControlEditor);
            this.splitMain.Panel2MinSize = 400;
            this.splitMain.Size = new System.Drawing.Size(1260, 506);
            this.splitMain.SplitterDistance = 330;
            this.splitMain.TabIndex = 2;
            // 
            // pnlTreeContainer
            // 
            this.pnlTreeContainer.Controls.Add(this.tvWebResources);
            this.pnlTreeContainer.Controls.Add(this.pnlTreeHeader);
            this.pnlTreeContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTreeContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlTreeContainer.Name = "pnlTreeContainer";
            this.pnlTreeContainer.Size = new System.Drawing.Size(330, 506);
            this.pnlTreeContainer.TabIndex = 0;
            // 
            // tvWebResources
            // 
            this.tvWebResources.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tvWebResources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvWebResources.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tvWebResources.HideSelection = false;
            this.tvWebResources.ItemHeight = 22;
            this.tvWebResources.Location = new System.Drawing.Point(0, 68);
            this.tvWebResources.Name = "tvWebResources";
            this.tvWebResources.Size = new System.Drawing.Size(330, 438);
            this.tvWebResources.TabIndex = 1;
            this.tvWebResources.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvWebResources_AfterSelect);
            // 
            // pnlTreeHeader
            // 
            this.pnlTreeHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTreeHeader.Controls.Add(this.btnCollapseAll);
            this.pnlTreeHeader.Controls.Add(this.btnExpandAll);
            this.pnlTreeHeader.Controls.Add(this.txtSearchTree);
            this.pnlTreeHeader.Controls.Add(this.lblSearchTree);
            this.pnlTreeHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTreeHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTreeHeader.Name = "pnlTreeHeader";
            this.pnlTreeHeader.Size = new System.Drawing.Size(330, 68);
            this.pnlTreeHeader.TabIndex = 0;
            // 
            // txtSearchTree
            // 
            this.txtSearchTree.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchTree.Location = new System.Drawing.Point(10, 32);
            this.txtSearchTree.Name = "txtSearchTree";
            this.txtSearchTree.Size = new System.Drawing.Size(310, 27);
            this.txtSearchTree.TabIndex = 1;
            this.txtSearchTree.TextChanged += new System.EventHandler(this.txtSearchTree_TextChanged);
            // 
            // lblSearchTree
            // 
            this.lblSearchTree.AutoSize = true;
            this.lblSearchTree.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSearchTree.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchTree.Location = new System.Drawing.Point(8, 8);
            this.lblSearchTree.Name = "lblSearchTree";
            this.lblSearchTree.Size = new System.Drawing.Size(126, 19);
            this.lblSearchTree.TabIndex = 0;
            this.lblSearchTree.Text = "Resource Explorer";
            // 
            // btnExpandAll
            // 
            this.btnExpandAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExpandAll.BackColor = System.Drawing.Color.White;
            this.btnExpandAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpandAll.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnExpandAll.Location = new System.Drawing.Point(195, 6);
            this.btnExpandAll.Name = "btnExpandAll";
            this.btnExpandAll.Size = new System.Drawing.Size(60, 23);
            this.btnExpandAll.TabIndex = 2;
            this.btnExpandAll.Text = "Expand";
            this.btnExpandAll.UseVisualStyleBackColor = false;
            this.btnExpandAll.Click += new System.EventHandler(this.btnExpandAll_Click);
            // 
            // btnCollapseAll
            // 
            this.btnCollapseAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCollapseAll.BackColor = System.Drawing.Color.White;
            this.btnCollapseAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCollapseAll.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnCollapseAll.Location = new System.Drawing.Point(260, 6);
            this.btnCollapseAll.Name = "btnCollapseAll";
            this.btnCollapseAll.Size = new System.Drawing.Size(60, 23);
            this.btnCollapseAll.TabIndex = 3;
            this.btnCollapseAll.Text = "Collapse";
            this.btnCollapseAll.UseVisualStyleBackColor = false;
            this.btnCollapseAll.Click += new System.EventHandler(this.btnCollapseAll_Click);
            // 
            // tabControlEditor
            // 
            this.tabControlEditor.Controls.Add(this.tabCodeEditor);
            this.tabControlEditor.Controls.Add(this.tabDiff);
            this.tabControlEditor.Controls.Add(this.tabLinter);
            this.tabControlEditor.Controls.Add(this.tabAssist);
            this.tabControlEditor.Controls.Add(this.tabSync);
            this.tabControlEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlEditor.Location = new System.Drawing.Point(0, 0);
            this.tabControlEditor.Name = "tabControlEditor";
            this.tabControlEditor.SelectedIndex = 0;
            this.tabControlEditor.Size = new System.Drawing.Size(926, 506);
            this.tabControlEditor.TabIndex = 0;
            this.tabControlEditor.SelectedIndexChanged += new System.EventHandler(this.tabControlEditor_SelectedIndexChanged);
            // 
            // tabCodeEditor
            // 
            this.tabCodeEditor.Controls.Add(this.splitEditorPreview);
            this.tabCodeEditor.Location = new System.Drawing.Point(4, 29);
            this.tabCodeEditor.Name = "tabCodeEditor";
            this.tabCodeEditor.Padding = new System.Windows.Forms.Padding(3);
            this.tabCodeEditor.Size = new System.Drawing.Size(918, 473);
            this.tabCodeEditor.Text = "📝 Code & Asset Studio";
            this.tabCodeEditor.UseVisualStyleBackColor = true;
            // 
            // splitEditorPreview
            // 
            this.splitEditorPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitEditorPreview.Location = new System.Drawing.Point(3, 3);
            this.splitEditorPreview.Name = "splitEditorPreview";
            // 
            // splitEditorPreview.Panel1
            // 
            this.splitEditorPreview.Panel1.Controls.Add(this.pnlEditorLeft);
            this.splitEditorPreview.Panel1.Controls.Add(this.pnlEditorSubToolbar);
            // 
            // splitEditorPreview.Panel2
            // 
            this.splitEditorPreview.Panel2.Controls.Add(this.pnlPreviewRight);
            this.splitEditorPreview.Panel2Collapsed = true;
            this.splitEditorPreview.Size = new System.Drawing.Size(912, 467);
            this.splitEditorPreview.SplitterDistance = 550;
            this.splitEditorPreview.TabIndex = 0;
            // 
            // pnlEditorLeft
            // 
            this.pnlEditorLeft.Controls.Add(this.txtCodeEditor);
            this.pnlEditorLeft.Controls.Add(this.txtLineNumbers);
            this.pnlEditorLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditorLeft.Location = new System.Drawing.Point(0, 36);
            this.pnlEditorLeft.Name = "pnlEditorLeft";
            this.pnlEditorLeft.Size = new System.Drawing.Size(912, 431);
            this.pnlEditorLeft.TabIndex = 1;
            // 
            // txtCodeEditor
            // 
            this.txtCodeEditor.AcceptsTab = true;
            this.txtCodeEditor.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCodeEditor.DetectUrls = false;
            this.txtCodeEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodeEditor.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.txtCodeEditor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtCodeEditor.Location = new System.Drawing.Point(45, 0);
            this.txtCodeEditor.Name = "txtCodeEditor";
            this.txtCodeEditor.Size = new System.Drawing.Size(867, 431);
            this.txtCodeEditor.TabIndex = 1;
            this.txtCodeEditor.Text = "";
            this.txtCodeEditor.WordWrap = false;
            this.txtCodeEditor.TextChanged += new System.EventHandler(this.txtCodeEditor_TextChanged);
            this.txtCodeEditor.VScroll += new System.EventHandler(this.txtCodeEditor_VScroll);
            // 
            // txtLineNumbers
            // 
            this.txtLineNumbers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtLineNumbers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLineNumbers.Dock = System.Windows.Forms.DockStyle.Left;
            this.txtLineNumbers.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.txtLineNumbers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtLineNumbers.Location = new System.Drawing.Point(0, 0);
            this.txtLineNumbers.Name = "txtLineNumbers";
            this.txtLineNumbers.ReadOnly = true;
            this.txtLineNumbers.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.None;
            this.txtLineNumbers.Size = new System.Drawing.Size(45, 431);
            this.txtLineNumbers.TabIndex = 0;
            this.txtLineNumbers.Text = "1";
            this.txtLineNumbers.WordWrap = false;
            // 
            // pnlEditorSubToolbar
            // 
            this.pnlEditorSubToolbar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlEditorSubToolbar.Controls.Add(this.btnQuickAssist);
            this.pnlEditorSubToolbar.Controls.Add(this.btnQuickSnippets);
            this.pnlEditorSubToolbar.Controls.Add(this.lblActiveFileMeta);
            this.pnlEditorSubToolbar.Controls.Add(this.lblActiveFilePath);
            this.pnlEditorSubToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditorSubToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlEditorSubToolbar.Name = "pnlEditorSubToolbar";
            this.pnlEditorSubToolbar.Size = new System.Drawing.Size(912, 36);
            this.pnlEditorSubToolbar.TabIndex = 0;
            // 
            // btnQuickSnippets
            // 
            this.btnQuickSnippets.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickSnippets.BackColor = System.Drawing.Color.White;
            this.btnQuickSnippets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickSnippets.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnQuickSnippets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnQuickSnippets.Location = new System.Drawing.Point(670, 5);
            this.btnQuickSnippets.Name = "btnQuickSnippets";
            this.btnQuickSnippets.Size = new System.Drawing.Size(105, 26);
            this.btnQuickSnippets.TabIndex = 2;
            this.btnQuickSnippets.Text = "⚡ Snippets ▾";
            this.btnQuickSnippets.UseVisualStyleBackColor = false;
            this.btnQuickSnippets.Click += new System.EventHandler(this.btnQuickSnippets_Click);
            // 
            // btnQuickAssist
            // 
            this.btnQuickAssist.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuickAssist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.btnQuickAssist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickAssist.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnQuickAssist.ForeColor = System.Drawing.Color.White;
            this.btnQuickAssist.Location = new System.Drawing.Point(783, 5);
            this.btnQuickAssist.Name = "btnQuickAssist";
            this.btnQuickAssist.Size = new System.Drawing.Size(120, 26);
            this.btnQuickAssist.TabIndex = 3;
            this.btnQuickAssist.Text = "✨ Coding Assist";
            this.btnQuickAssist.UseVisualStyleBackColor = false;
            this.btnQuickAssist.Click += new System.EventHandler(this.btnQuickAssist_Click);
            // 
            // lblActiveFilePath
            // 
            this.lblActiveFilePath.AutoSize = true;
            this.lblActiveFilePath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblActiveFilePath.Location = new System.Drawing.Point(8, 8);
            this.lblActiveFilePath.Name = "lblActiveFilePath";
            this.lblActiveFilePath.Size = new System.Drawing.Size(183, 20);
            this.lblActiveFilePath.TabIndex = 0;
            this.lblActiveFilePath.Text = "No web resource loaded.";
            // 
            // lblActiveFileMeta
            // 
            this.lblActiveFileMeta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveFileMeta.AutoSize = true;
            this.lblActiveFileMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblActiveFileMeta.Location = new System.Drawing.Point(450, 8);
            this.lblActiveFileMeta.Name = "lblActiveFileMeta";
            this.lblActiveFileMeta.Size = new System.Drawing.Size(0, 20);
            this.lblActiveFileMeta.TabIndex = 1;
            // 
            // pnlPreviewRight
            // 
            this.pnlPreviewRight.BackColor = System.Drawing.Color.White;
            this.pnlPreviewRight.Controls.Add(this.wbHtmlPreview);
            this.pnlPreviewRight.Controls.Add(this.picImagePreview);
            this.pnlPreviewRight.Controls.Add(this.lblPreviewHeader);
            this.pnlPreviewRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreviewRight.Location = new System.Drawing.Point(0, 0);
            this.pnlPreviewRight.Name = "pnlPreviewRight";
            this.pnlPreviewRight.Size = new System.Drawing.Size(96, 100);
            this.pnlPreviewRight.TabIndex = 0;
            // 
            // picImagePreview
            // 
            this.picImagePreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.picImagePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picImagePreview.Location = new System.Drawing.Point(0, 32);
            this.picImagePreview.Name = "picImagePreview";
            this.picImagePreview.Size = new System.Drawing.Size(96, 68);
            this.picImagePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picImagePreview.TabIndex = 1;
            this.picImagePreview.TabStop = false;
            // 
            // wbHtmlPreview
            // 
            this.wbHtmlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wbHtmlPreview.Location = new System.Drawing.Point(0, 32);
            this.wbHtmlPreview.MinimumSize = new System.Drawing.Size(20, 20);
            this.wbHtmlPreview.Name = "wbHtmlPreview";
            this.wbHtmlPreview.ScriptErrorsSuppressed = true;
            this.wbHtmlPreview.Size = new System.Drawing.Size(96, 68);
            this.wbHtmlPreview.TabIndex = 2;
            // 
            // lblPreviewHeader
            // 
            this.lblPreviewHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPreviewHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPreviewHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPreviewHeader.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewHeader.Name = "lblPreviewHeader";
            this.lblPreviewHeader.Padding = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.lblPreviewHeader.Size = new System.Drawing.Size(96, 32);
            this.lblPreviewHeader.TabIndex = 0;
            this.lblPreviewHeader.Text = "👁 Live Preview";
            // 
            // tabDiff
            // 
            this.tabDiff.Controls.Add(this.splitDiff);
            this.tabDiff.Controls.Add(this.pnlDiffTop);
            this.tabDiff.Location = new System.Drawing.Point(4, 29);
            this.tabDiff.Name = "tabDiff";
            this.tabDiff.Padding = new System.Windows.Forms.Padding(3);
            this.tabDiff.Size = new System.Drawing.Size(918, 473);
            this.tabDiff.Text = "⚖ Version Diff Comparator";
            this.tabDiff.UseVisualStyleBackColor = true;
            // 
            // splitDiff
            // 
            this.splitDiff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDiff.Location = new System.Drawing.Point(3, 45);
            this.splitDiff.Name = "splitDiff";
            // 
            // splitDiff.Panel1
            // 
            this.splitDiff.Panel1.Controls.Add(this.txtDiffPublished);
            this.splitDiff.Panel1.Controls.Add(this.lblDiffPublishedTitle);
            // 
            // splitDiff.Panel2
            // 
            this.splitDiff.Panel2.Controls.Add(this.txtDiffWorking);
            this.splitDiff.Panel2.Controls.Add(this.lblDiffWorkingTitle);
            this.splitDiff.Size = new System.Drawing.Size(912, 425);
            this.splitDiff.SplitterDistance = 450;
            this.splitDiff.TabIndex = 1;
            // 
            // txtDiffPublished
            // 
            this.txtDiffPublished.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.txtDiffPublished.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiffPublished.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiffPublished.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtDiffPublished.Location = new System.Drawing.Point(0, 28);
            this.txtDiffPublished.Name = "txtDiffPublished";
            this.txtDiffPublished.ReadOnly = true;
            this.txtDiffPublished.Size = new System.Drawing.Size(450, 397);
            this.txtDiffPublished.TabIndex = 1;
            this.txtDiffPublished.Text = "";
            this.txtDiffPublished.WordWrap = false;
            // 
            // lblDiffPublishedTitle
            // 
            this.lblDiffPublishedTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblDiffPublishedTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDiffPublishedTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiffPublishedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblDiffPublishedTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDiffPublishedTitle.Name = "lblDiffPublishedTitle";
            this.lblDiffPublishedTitle.Padding = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.lblDiffPublishedTitle.Size = new System.Drawing.Size(450, 28);
            this.lblDiffPublishedTitle.TabIndex = 0;
            this.lblDiffPublishedTitle.Text = "☁ Currently Published in Dataverse";
            // 
            // txtDiffWorking
            // 
            this.txtDiffWorking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(253)))), ((int)(((byte)(244)))));
            this.txtDiffWorking.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiffWorking.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiffWorking.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtDiffWorking.Location = new System.Drawing.Point(0, 28);
            this.txtDiffWorking.Name = "txtDiffWorking";
            this.txtDiffWorking.ReadOnly = true;
            this.txtDiffWorking.Size = new System.Drawing.Size(458, 397);
            this.txtDiffWorking.TabIndex = 1;
            this.txtDiffWorking.Text = "";
            this.txtDiffWorking.WordWrap = false;
            // 
            // lblDiffWorkingTitle
            // 
            this.lblDiffWorkingTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblDiffWorkingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDiffWorkingTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiffWorkingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblDiffWorkingTitle.Location = new System.Drawing.Point(0, 0);
            this.lblDiffWorkingTitle.Name = "lblDiffWorkingTitle";
            this.lblDiffWorkingTitle.Padding = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.lblDiffWorkingTitle.Size = new System.Drawing.Size(458, 28);
            this.lblDiffWorkingTitle.TabIndex = 0;
            this.lblDiffWorkingTitle.Text = "✏ Working Draft / Current Editor";
            // 
            // pnlDiffTop
            // 
            this.pnlDiffTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDiffTop.Controls.Add(this.btnRevertToPublished);
            this.pnlDiffTop.Controls.Add(this.lblDiffSummary);
            this.pnlDiffTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDiffTop.Location = new System.Drawing.Point(3, 3);
            this.pnlDiffTop.Name = "pnlDiffTop";
            this.pnlDiffTop.Size = new System.Drawing.Size(912, 42);
            this.pnlDiffTop.TabIndex = 0;
            // 
            // btnRevertToPublished
            // 
            this.btnRevertToPublished.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRevertToPublished.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRevertToPublished.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRevertToPublished.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRevertToPublished.ForeColor = System.Drawing.Color.White;
            this.btnRevertToPublished.Location = new System.Drawing.Point(715, 6);
            this.btnRevertToPublished.Name = "btnRevertToPublished";
            this.btnRevertToPublished.Size = new System.Drawing.Size(185, 30);
            this.btnRevertToPublished.TabIndex = 1;
            this.btnRevertToPublished.Text = "↩ Revert to Published";
            this.btnRevertToPublished.UseVisualStyleBackColor = false;
            this.btnRevertToPublished.Click += new System.EventHandler(this.btnRevertToPublished_Click);
            // 
            // lblDiffSummary
            // 
            this.lblDiffSummary.AutoSize = true;
            this.lblDiffSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDiffSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDiffSummary.Location = new System.Drawing.Point(8, 11);
            this.lblDiffSummary.Name = "lblDiffSummary";
            this.lblDiffSummary.Size = new System.Drawing.Size(380, 20);
            this.lblDiffSummary.TabIndex = 0;
            this.lblDiffSummary.Text = "Comparing active draft against Dataverse published...";
            // 
            // tabLinter
            // 
            this.tabLinter.Controls.Add(this.dgvLinter);
            this.tabLinter.Controls.Add(this.pnlLinterTop);
            this.tabLinter.Location = new System.Drawing.Point(4, 29);
            this.tabLinter.Name = "tabLinter";
            this.tabLinter.Padding = new System.Windows.Forms.Padding(3);
            this.tabLinter.Size = new System.Drawing.Size(918, 473);
            this.tabLinter.TabIndex = 2;
            this.tabLinter.Text = "🛡 D365 Code Linter";
            this.tabLinter.UseVisualStyleBackColor = true;
            // 
            // dgvLinter
            // 
            this.dgvLinter.AllowUserToAddRows = false;
            this.dgvLinter.AllowUserToDeleteRows = false;
            this.dgvLinter.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLinter.BackgroundColor = System.Drawing.Color.White;
            this.dgvLinter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLinter.Location = new System.Drawing.Point(3, 45);
            this.dgvLinter.Name = "dgvLinter";
            this.dgvLinter.ReadOnly = true;
            this.dgvLinter.RowHeadersVisible = false;
            this.dgvLinter.RowHeadersWidth = 51;
            this.dgvLinter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinter.Size = new System.Drawing.Size(912, 425);
            this.dgvLinter.TabIndex = 1;
            this.dgvLinter.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLinter_CellFormatting);
            this.dgvLinter.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLinter_CellDoubleClick);
            // 
            // pnlLinterTop
            // 
            this.pnlLinterTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlLinterTop.Controls.Add(this.btnScanAllSolution);
            this.pnlLinterTop.Controls.Add(this.btnApplyQuickFix);
            this.pnlLinterTop.Controls.Add(this.lblLinterSummary);
            this.pnlLinterTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLinterTop.Location = new System.Drawing.Point(3, 3);
            this.pnlLinterTop.Name = "pnlLinterTop";
            this.pnlLinterTop.Size = new System.Drawing.Size(912, 42);
            this.pnlLinterTop.TabIndex = 0;
            // 
            // btnScanAllSolution
            // 
            this.btnScanAllSolution.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnScanAllSolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnScanAllSolution.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScanAllSolution.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnScanAllSolution.ForeColor = System.Drawing.Color.White;
            this.btnScanAllSolution.Location = new System.Drawing.Point(515, 6);
            this.btnScanAllSolution.Name = "btnScanAllSolution";
            this.btnScanAllSolution.Size = new System.Drawing.Size(190, 30);
            this.btnScanAllSolution.TabIndex = 2;
            this.btnScanAllSolution.Text = "🔍 Audit All Resources";
            this.btnScanAllSolution.UseVisualStyleBackColor = false;
            this.btnScanAllSolution.Click += new System.EventHandler(this.btnScanAllSolution_Click);
            // 
            // btnApplyQuickFix
            // 
            this.btnApplyQuickFix.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyQuickFix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnApplyQuickFix.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyQuickFix.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnApplyQuickFix.ForeColor = System.Drawing.Color.White;
            this.btnApplyQuickFix.Location = new System.Drawing.Point(715, 6);
            this.btnApplyQuickFix.Name = "btnApplyQuickFix";
            this.btnApplyQuickFix.Size = new System.Drawing.Size(185, 30);
            this.btnApplyQuickFix.TabIndex = 1;
            this.btnApplyQuickFix.Text = "⚡ Apply Selected Fix";
            this.btnApplyQuickFix.UseVisualStyleBackColor = false;
            this.btnApplyQuickFix.Click += new System.EventHandler(this.btnApplyQuickFix_Click);
            // 
            // lblLinterSummary
            // 
            this.lblLinterSummary.AutoSize = true;
            this.lblLinterSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLinterSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblLinterSummary.Location = new System.Drawing.Point(8, 11);
            this.lblLinterSummary.Name = "lblLinterSummary";
            this.lblLinterSummary.Size = new System.Drawing.Size(350, 20);
            this.lblLinterSummary.TabIndex = 0;
            this.lblLinterSummary.Text = "Code analysis: 0 issues detected in active script.";
            // 
            // tabAssist
            // 
            this.tabAssist.Controls.Add(this.splitAssist);
            this.tabAssist.Controls.Add(this.pnlAssistTop);
            this.tabAssist.Location = new System.Drawing.Point(4, 29);
            this.tabAssist.Name = "tabAssist";
            this.tabAssist.Padding = new System.Windows.Forms.Padding(3);
            this.tabAssist.Size = new System.Drawing.Size(918, 473);
            this.tabAssist.TabIndex = 3;
            this.tabAssist.Text = "✨ D365 Coding Assist";
            this.tabAssist.UseVisualStyleBackColor = true;
            // 
            // pnlAssistTop
            // 
            this.pnlAssistTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlAssistTop.Controls.Add(this.btnModernizeActive);
            this.pnlAssistTop.Controls.Add(this.btnCopySnippet);
            this.pnlAssistTop.Controls.Add(this.btnInsertSnippet);
            this.pnlAssistTop.Controls.Add(this.cboAssistSnippet);
            this.pnlAssistTop.Controls.Add(this.lblAssistSnippet);
            this.pnlAssistTop.Controls.Add(this.cboAssistCategory);
            this.pnlAssistTop.Controls.Add(this.lblAssistCategory);
            this.pnlAssistTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAssistTop.Location = new System.Drawing.Point(3, 3);
            this.pnlAssistTop.Name = "pnlAssistTop";
            this.pnlAssistTop.Size = new System.Drawing.Size(912, 44);
            this.pnlAssistTop.TabIndex = 0;
            // 
            // lblAssistCategory
            // 
            this.lblAssistCategory.AutoSize = true;
            this.lblAssistCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAssistCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAssistCategory.Location = new System.Drawing.Point(6, 12);
            this.lblAssistCategory.Name = "lblAssistCategory";
            this.lblAssistCategory.Size = new System.Drawing.Size(73, 19);
            this.lblAssistCategory.TabIndex = 0;
            this.lblAssistCategory.Text = "Category:";
            // 
            // cboAssistCategory
            // 
            this.cboAssistCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboAssistCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboAssistCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssistCategory.FormattingEnabled = true;
            this.cboAssistCategory.Location = new System.Drawing.Point(82, 8);
            this.cboAssistCategory.Name = "cboAssistCategory";
            this.cboAssistCategory.Size = new System.Drawing.Size(185, 28);
            this.cboAssistCategory.TabIndex = 1;
            this.cboAssistCategory.SelectedIndexChanged += new System.EventHandler(this.cboAssistCategory_SelectedIndexChanged);
            // 
            // lblAssistSnippet
            // 
            this.lblAssistSnippet.AutoSize = true;
            this.lblAssistSnippet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAssistSnippet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblAssistSnippet.Location = new System.Drawing.Point(276, 12);
            this.lblAssistSnippet.Name = "lblAssistSnippet";
            this.lblAssistSnippet.Size = new System.Drawing.Size(63, 19);
            this.lblAssistSnippet.TabIndex = 2;
            this.lblAssistSnippet.Text = "Snippet:";
            // 
            // cboAssistSnippet
            // 
            this.cboAssistSnippet.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboAssistSnippet.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboAssistSnippet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssistSnippet.FormattingEnabled = true;
            this.cboAssistSnippet.Location = new System.Drawing.Point(342, 8);
            this.cboAssistSnippet.Name = "cboAssistSnippet";
            this.cboAssistSnippet.Size = new System.Drawing.Size(215, 28);
            this.cboAssistSnippet.TabIndex = 3;
            this.cboAssistSnippet.SelectedIndexChanged += new System.EventHandler(this.cboAssistSnippet_SelectedIndexChanged);
            // 
            // btnInsertSnippet
            // 
            this.btnInsertSnippet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnInsertSnippet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsertSnippet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnInsertSnippet.ForeColor = System.Drawing.Color.White;
            this.btnInsertSnippet.Location = new System.Drawing.Point(565, 7);
            this.btnInsertSnippet.Name = "btnInsertSnippet";
            this.btnInsertSnippet.Size = new System.Drawing.Size(145, 30);
            this.btnInsertSnippet.TabIndex = 4;
            this.btnInsertSnippet.Text = "➕ Insert into Editor";
            this.btnInsertSnippet.UseVisualStyleBackColor = false;
            this.btnInsertSnippet.Click += new System.EventHandler(this.btnInsertSnippet_Click);
            // 
            // btnCopySnippet
            // 
            this.btnCopySnippet.BackColor = System.Drawing.Color.White;
            this.btnCopySnippet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopySnippet.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnCopySnippet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnCopySnippet.Location = new System.Drawing.Point(716, 7);
            this.btnCopySnippet.Name = "btnCopySnippet";
            this.btnCopySnippet.Size = new System.Drawing.Size(95, 30);
            this.btnCopySnippet.TabIndex = 5;
            this.btnCopySnippet.Text = "📋 Copy";
            this.btnCopySnippet.UseVisualStyleBackColor = false;
            this.btnCopySnippet.Click += new System.EventHandler(this.btnCopySnippet_Click);
            // 
            // btnModernizeActive
            // 
            this.btnModernizeActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModernizeActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnModernizeActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModernizeActive.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnModernizeActive.ForeColor = System.Drawing.Color.White;
            this.btnModernizeActive.Location = new System.Drawing.Point(816, 7);
            this.btnModernizeActive.Name = "btnModernizeActive";
            this.btnModernizeActive.Size = new System.Drawing.Size(90, 30);
            this.btnModernizeActive.TabIndex = 6;
            this.btnModernizeActive.Text = "⚡ Modernize";
            this.btnModernizeActive.UseVisualStyleBackColor = false;
            this.btnModernizeActive.Click += new System.EventHandler(this.btnModernizeActive_Click);
            // 
            // splitAssist
            // 
            this.splitAssist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAssist.Location = new System.Drawing.Point(3, 47);
            this.splitAssist.Name = "splitAssist";
            // 
            // splitAssist.Panel1
            // 
            this.splitAssist.Panel1.Controls.Add(this.grpWebApiGenerator);
            this.splitAssist.Panel1.Controls.Add(this.grpSnippetMeta);
            // 
            // splitAssist.Panel2
            // 
            this.splitAssist.Panel2.Controls.Add(this.txtSnippetPreview);
            this.splitAssist.Panel2.Controls.Add(this.pnlSnippetPreviewHeader);
            this.splitAssist.Size = new System.Drawing.Size(912, 423);
            this.splitAssist.SplitterDistance = 370;
            this.splitAssist.TabIndex = 1;
            // 
            // grpSnippetMeta
            // 
            this.grpSnippetMeta.Controls.Add(this.lnkSnippetDoc);
            this.grpSnippetMeta.Controls.Add(this.txtSnippetDesc);
            this.grpSnippetMeta.Controls.Add(this.lblSnippetTitle);
            this.grpSnippetMeta.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSnippetMeta.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpSnippetMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpSnippetMeta.Location = new System.Drawing.Point(0, 0);
            this.grpSnippetMeta.Name = "grpSnippetMeta";
            this.grpSnippetMeta.Size = new System.Drawing.Size(370, 130);
            this.grpSnippetMeta.TabIndex = 0;
            this.grpSnippetMeta.TabStop = false;
            this.grpSnippetMeta.Text = "Snippet Overview & Best Practice";
            // 
            // lblSnippetTitle
            // 
            this.lblSnippetTitle.AutoSize = true;
            this.lblSnippetTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSnippetTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(165)))), ((int)(((byte)(233)))));
            this.lblSnippetTitle.Location = new System.Drawing.Point(8, 20);
            this.lblSnippetTitle.Name = "lblSnippetTitle";
            this.lblSnippetTitle.Size = new System.Drawing.Size(147, 20);
            this.lblSnippetTitle.TabIndex = 0;
            this.lblSnippetTitle.Text = "Select or configure...";
            // 
            // txtSnippetDesc
            // 
            this.txtSnippetDesc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSnippetDesc.BackColor = System.Drawing.Color.White;
            this.txtSnippetDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSnippetDesc.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.txtSnippetDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtSnippetDesc.Location = new System.Drawing.Point(10, 42);
            this.txtSnippetDesc.Multiline = true;
            this.txtSnippetDesc.Name = "txtSnippetDesc";
            this.txtSnippetDesc.ReadOnly = true;
            this.txtSnippetDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSnippetDesc.Size = new System.Drawing.Size(350, 56);
            this.txtSnippetDesc.TabIndex = 1;
            // 
            // lnkSnippetDoc
            // 
            this.lnkSnippetDoc.AutoSize = true;
            this.lnkSnippetDoc.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lnkSnippetDoc.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lnkSnippetDoc.Location = new System.Drawing.Point(8, 105);
            this.lnkSnippetDoc.Name = "lnkSnippetDoc";
            this.lnkSnippetDoc.Size = new System.Drawing.Size(256, 19);
            this.lnkSnippetDoc.TabIndex = 2;
            this.lnkSnippetDoc.TabStop = true;
            this.lnkSnippetDoc.Text = "📖 Official Microsoft Client API Docs ↗";
            this.lnkSnippetDoc.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkSnippetDoc_LinkClicked);
            // 
            // grpWebApiGenerator
            // 
            this.grpWebApiGenerator.Controls.Add(this.btnWrapTryCatchInAssist);
            this.grpWebApiGenerator.Controls.Add(this.btnGenerateWebApi);
            this.grpWebApiGenerator.Controls.Add(this.cboAssistFilterPreset);
            this.grpWebApiGenerator.Controls.Add(this.lblAssistFilter);
            this.grpWebApiGenerator.Controls.Add(this.txtAssistColumns);
            this.grpWebApiGenerator.Controls.Add(this.lblAssistColumns);
            this.grpWebApiGenerator.Controls.Add(this.cboAssistOperation);
            this.grpWebApiGenerator.Controls.Add(this.lblAssistOperation);
            this.grpWebApiGenerator.Controls.Add(this.cboAssistEntity);
            this.grpWebApiGenerator.Controls.Add(this.lblAssistEntity);
            this.grpWebApiGenerator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpWebApiGenerator.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.grpWebApiGenerator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpWebApiGenerator.Location = new System.Drawing.Point(0, 130);
            this.grpWebApiGenerator.Name = "grpWebApiGenerator";
            this.grpWebApiGenerator.Size = new System.Drawing.Size(370, 293);
            this.grpWebApiGenerator.TabIndex = 1;
            this.grpWebApiGenerator.TabStop = false;
            this.grpWebApiGenerator.Text = "🚀 Interactive Web API Generator";
            // 
            // lblAssistEntity
            // 
            this.lblAssistEntity.AutoSize = true;
            this.lblAssistEntity.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAssistEntity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAssistEntity.Location = new System.Drawing.Point(8, 22);
            this.lblAssistEntity.Name = "lblAssistEntity";
            this.lblAssistEntity.Size = new System.Drawing.Size(86, 19);
            this.lblAssistEntity.TabIndex = 0;
            this.lblAssistEntity.Text = "Target Entity:";
            // 
            // cboAssistEntity
            // 
            this.cboAssistEntity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAssistEntity.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboAssistEntity.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboAssistEntity.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cboAssistEntity.FormattingEnabled = true;
            this.cboAssistEntity.Location = new System.Drawing.Point(10, 42);
            this.cboAssistEntity.Name = "cboAssistEntity";
            this.cboAssistEntity.Size = new System.Drawing.Size(350, 27);
            this.cboAssistEntity.TabIndex = 1;
            // 
            // lblAssistOperation
            // 
            this.lblAssistOperation.AutoSize = true;
            this.lblAssistOperation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAssistOperation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAssistOperation.Location = new System.Drawing.Point(8, 72);
            this.lblAssistOperation.Name = "lblAssistOperation";
            this.lblAssistOperation.Size = new System.Drawing.Size(79, 19);
            this.lblAssistOperation.TabIndex = 2;
            this.lblAssistOperation.Text = "Operation:";
            // 
            // cboAssistOperation
            // 
            this.cboAssistOperation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAssistOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAssistOperation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cboAssistOperation.FormattingEnabled = true;
            this.cboAssistOperation.Location = new System.Drawing.Point(10, 92);
            this.cboAssistOperation.Name = "cboAssistOperation";
            this.cboAssistOperation.Size = new System.Drawing.Size(350, 27);
            this.cboAssistOperation.TabIndex = 3;
            // 
            // lblAssistColumns
            // 
            this.lblAssistColumns.AutoSize = true;
            this.lblAssistColumns.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAssistColumns.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAssistColumns.Location = new System.Drawing.Point(8, 122);
            this.lblAssistColumns.Name = "lblAssistColumns";
            this.lblAssistColumns.Size = new System.Drawing.Size(155, 19);
            this.lblAssistColumns.TabIndex = 4;
            this.lblAssistColumns.Text = "Select Columns ($select):";
            // 
            // txtAssistColumns
            // 
            this.txtAssistColumns.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAssistColumns.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.txtAssistColumns.Location = new System.Drawing.Point(10, 142);
            this.txtAssistColumns.Name = "txtAssistColumns";
            this.txtAssistColumns.Size = new System.Drawing.Size(350, 26);
            this.txtAssistColumns.TabIndex = 5;
            this.txtAssistColumns.Text = "name,telephone1,createdon";
            // 
            // lblAssistFilter
            // 
            this.lblAssistFilter.AutoSize = true;
            this.lblAssistFilter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblAssistFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAssistFilter.Location = new System.Drawing.Point(8, 172);
            this.lblAssistFilter.Name = "lblAssistFilter";
            this.lblAssistFilter.Size = new System.Drawing.Size(142, 19);
            this.lblAssistFilter.TabIndex = 6;
            this.lblAssistFilter.Text = "Filter Preset ($filter):";
            // 
            // cboAssistFilterPreset
            // 
            this.cboAssistFilterPreset.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboAssistFilterPreset.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboAssistFilterPreset.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboAssistFilterPreset.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cboAssistFilterPreset.FormattingEnabled = true;
            this.cboAssistFilterPreset.Location = new System.Drawing.Point(10, 192);
            this.cboAssistFilterPreset.Name = "cboAssistFilterPreset";
            this.cboAssistFilterPreset.Size = new System.Drawing.Size(350, 27);
            this.cboAssistFilterPreset.TabIndex = 7;
            // 
            // btnGenerateWebApi
            // 
            this.btnGenerateWebApi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerateWebApi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnGenerateWebApi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateWebApi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerateWebApi.ForeColor = System.Drawing.Color.White;
            this.btnGenerateWebApi.Location = new System.Drawing.Point(10, 226);
            this.btnGenerateWebApi.Name = "btnGenerateWebApi";
            this.btnGenerateWebApi.Size = new System.Drawing.Size(350, 28);
            this.btnGenerateWebApi.TabIndex = 8;
            this.btnGenerateWebApi.Text = "⚡ Generate Web API Snippet";
            this.btnGenerateWebApi.UseVisualStyleBackColor = false;
            this.btnGenerateWebApi.Click += new System.EventHandler(this.btnGenerateWebApi_Click);
            // 
            // btnWrapTryCatchInAssist
            // 
            this.btnWrapTryCatchInAssist.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWrapTryCatchInAssist.BackColor = System.Drawing.Color.White;
            this.btnWrapTryCatchInAssist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWrapTryCatchInAssist.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.btnWrapTryCatchInAssist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnWrapTryCatchInAssist.Location = new System.Drawing.Point(10, 258);
            this.btnWrapTryCatchInAssist.Name = "btnWrapTryCatchInAssist";
            this.btnWrapTryCatchInAssist.Size = new System.Drawing.Size(350, 28);
            this.btnWrapTryCatchInAssist.TabIndex = 9;
            this.btnWrapTryCatchInAssist.Text = "🛡 Wrap Active Code in Error Boundary";
            this.btnWrapTryCatchInAssist.UseVisualStyleBackColor = false;
            this.btnWrapTryCatchInAssist.Click += new System.EventHandler(this.btnWrapTryCatchInAssist_Click);
            // 
            // pnlSnippetPreviewHeader
            // 
            this.pnlSnippetPreviewHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlSnippetPreviewHeader.Controls.Add(this.lblAssistPreviewTitle);
            this.pnlSnippetPreviewHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSnippetPreviewHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlSnippetPreviewHeader.Name = "pnlSnippetPreviewHeader";
            this.pnlSnippetPreviewHeader.Size = new System.Drawing.Size(538, 28);
            this.pnlSnippetPreviewHeader.TabIndex = 0;
            // 
            // lblAssistPreviewTitle
            // 
            this.lblAssistPreviewTitle.AutoSize = true;
            this.lblAssistPreviewTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAssistPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblAssistPreviewTitle.Location = new System.Drawing.Point(8, 5);
            this.lblAssistPreviewTitle.Name = "lblAssistPreviewTitle";
            this.lblAssistPreviewTitle.Size = new System.Drawing.Size(332, 19);
            this.lblAssistPreviewTitle.TabIndex = 0;
            this.lblAssistPreviewTitle.Text = "Code Snippet / Generated Code (JavaScript ES6+)";
            // 
            // txtSnippetPreview
            // 
            this.txtSnippetPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtSnippetPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSnippetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSnippetPreview.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtSnippetPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtSnippetPreview.Location = new System.Drawing.Point(0, 28);
            this.txtSnippetPreview.Name = "txtSnippetPreview";
            this.txtSnippetPreview.Size = new System.Drawing.Size(538, 395);
            this.txtSnippetPreview.TabIndex = 1;
            this.txtSnippetPreview.Text = "";
            this.txtSnippetPreview.WordWrap = false;
            // 
            // tabSync
            // 
            this.tabSync.Controls.Add(this.dgvSync);
            this.tabSync.Controls.Add(this.pnlSyncTop);
            this.tabSync.Location = new System.Drawing.Point(4, 29);
            this.tabSync.Name = "tabSync";
            this.tabSync.Padding = new System.Windows.Forms.Padding(3);
            this.tabSync.Size = new System.Drawing.Size(918, 473);
            this.tabSync.TabIndex = 4;
            this.tabSync.Text = "📁 Local Folder Disk Sync";
            this.tabSync.UseVisualStyleBackColor = true;
            // 
            // dgvSync
            // 
            this.dgvSync.AllowUserToAddRows = false;
            this.dgvSync.AllowUserToDeleteRows = false;
            this.dgvSync.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSync.BackgroundColor = System.Drawing.Color.White;
            this.dgvSync.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSync.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSync.Location = new System.Drawing.Point(3, 49);
            this.dgvSync.Name = "dgvSync";
            this.dgvSync.ReadOnly = true;
            this.dgvSync.RowHeadersVisible = false;
            this.dgvSync.RowHeadersWidth = 51;
            this.dgvSync.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSync.Size = new System.Drawing.Size(912, 421);
            this.dgvSync.TabIndex = 1;
            this.dgvSync.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSync_CellFormatting);
            // 
            // pnlSyncTop
            // 
            this.pnlSyncTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlSyncTop.Controls.Add(this.btnBatchExportSync);
            this.pnlSyncTop.Controls.Add(this.btnBatchUploadSync);
            this.pnlSyncTop.Controls.Add(this.btnScanSync);
            this.pnlSyncTop.Controls.Add(this.btnBrowseLocalFolder);
            this.pnlSyncTop.Controls.Add(this.txtLocalFolderPath);
            this.pnlSyncTop.Controls.Add(this.lblLocalFolder);
            this.pnlSyncTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSyncTop.Location = new System.Drawing.Point(3, 3);
            this.pnlSyncTop.Name = "pnlSyncTop";
            this.pnlSyncTop.Size = new System.Drawing.Size(912, 46);
            this.pnlSyncTop.TabIndex = 0;
            // 
            // lblLocalFolder
            // 
            this.lblLocalFolder.AutoSize = true;
            this.lblLocalFolder.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLocalFolder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblLocalFolder.Location = new System.Drawing.Point(6, 13);
            this.lblLocalFolder.Name = "lblLocalFolder";
            this.lblLocalFolder.Size = new System.Drawing.Size(98, 19);
            this.lblLocalFolder.TabIndex = 0;
            this.lblLocalFolder.Text = "Local Folder:";
            // 
            // txtLocalFolderPath
            // 
            this.txtLocalFolderPath.Location = new System.Drawing.Point(108, 9);
            this.txtLocalFolderPath.Name = "txtLocalFolderPath";
            this.txtLocalFolderPath.Size = new System.Drawing.Size(260, 27);
            this.txtLocalFolderPath.TabIndex = 1;
            // 
            // btnBrowseLocalFolder
            // 
            this.btnBrowseLocalFolder.BackColor = System.Drawing.Color.White;
            this.btnBrowseLocalFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseLocalFolder.Location = new System.Drawing.Point(374, 8);
            this.btnBrowseLocalFolder.Name = "btnBrowseLocalFolder";
            this.btnBrowseLocalFolder.Size = new System.Drawing.Size(75, 29);
            this.btnBrowseLocalFolder.TabIndex = 2;
            this.btnBrowseLocalFolder.Text = "Browse...";
            this.btnBrowseLocalFolder.UseVisualStyleBackColor = false;
            this.btnBrowseLocalFolder.Click += new System.EventHandler(this.btnBrowseLocalFolder_Click);
            // 
            // btnScanSync
            // 
            this.btnScanSync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnScanSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScanSync.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnScanSync.ForeColor = System.Drawing.Color.White;
            this.btnScanSync.Location = new System.Drawing.Point(455, 8);
            this.btnScanSync.Name = "btnScanSync";
            this.btnScanSync.Size = new System.Drawing.Size(120, 29);
            this.btnScanSync.TabIndex = 3;
            this.btnScanSync.Text = "🔄 Scan Sync";
            this.btnScanSync.UseVisualStyleBackColor = false;
            this.btnScanSync.Click += new System.EventHandler(this.btnScanSync_Click);
            // 
            // btnBatchUploadSync
            // 
            this.btnBatchUploadSync.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBatchUploadSync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnBatchUploadSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatchUploadSync.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnBatchUploadSync.ForeColor = System.Drawing.Color.White;
            this.btnBatchUploadSync.Location = new System.Drawing.Point(582, 8);
            this.btnBatchUploadSync.Name = "btnBatchUploadSync";
            this.btnBatchUploadSync.Size = new System.Drawing.Size(160, 29);
            this.btnBatchUploadSync.TabIndex = 4;
            this.btnBatchUploadSync.Text = "⬆ Upload & Publish";
            this.btnBatchUploadSync.UseVisualStyleBackColor = false;
            this.btnBatchUploadSync.Click += new System.EventHandler(this.btnBatchUploadSync_Click);
            // 
            // btnBatchExportSync
            // 
            this.btnBatchExportSync.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBatchExportSync.BackColor = System.Drawing.Color.White;
            this.btnBatchExportSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatchExportSync.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnBatchExportSync.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnBatchExportSync.Location = new System.Drawing.Point(748, 8);
            this.btnBatchExportSync.Name = "btnBatchExportSync";
            this.btnBatchExportSync.Size = new System.Drawing.Size(155, 29);
            this.btnBatchExportSync.TabIndex = 5;
            this.btnBatchExportSync.Text = "⬇ Download to Disk";
            this.btnBatchExportSync.UseVisualStyleBackColor = false;
            this.btnBatchExportSync.Click += new System.EventHandler(this.btnBatchExportSync_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 666);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1260, 26);
            this.statusStrip1.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1045, 20);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready. Connect to Dataverse to explore and edit web resources.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(200, 18);
            this.progressBar.Visible = false;
            // 
            // WebResourceManagerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "WebResourceManagerControl";
            this.Size = new System.Drawing.Size(1260, 692);
            this.Load += new System.EventHandler(this.WebResourceManagerControl_Load);
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.pnlCardTotal.ResumeLayout(false);
            this.pnlCardTotal.PerformLayout();
            this.pnlCardSolution.ResumeLayout(false);
            this.pnlCardSolution.PerformLayout();
            this.pnlCardDirty.ResumeLayout(false);
            this.pnlCardDirty.PerformLayout();
            this.pnlCardLinter.ResumeLayout(false);
            this.pnlCardLinter.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.pnlTreeContainer.ResumeLayout(false);
            this.pnlTreeHeader.ResumeLayout(false);
            this.pnlTreeHeader.PerformLayout();
            this.tabControlEditor.ResumeLayout(false);
            this.tabCodeEditor.ResumeLayout(false);
            this.splitEditorPreview.Panel1.ResumeLayout(false);
            this.splitEditorPreview.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitEditorPreview)).EndInit();
            this.splitEditorPreview.ResumeLayout(false);
            this.pnlEditorLeft.ResumeLayout(false);
            this.pnlEditorSubToolbar.ResumeLayout(false);
            this.pnlEditorSubToolbar.PerformLayout();
            this.pnlPreviewRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picImagePreview)).EndInit();
            this.tabDiff.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDiff)).EndInit();
            this.splitDiff.Panel1.ResumeLayout(false);
            this.splitDiff.Panel2.ResumeLayout(false);
            this.splitDiff.ResumeLayout(false);
            this.pnlDiffTop.ResumeLayout(false);
            this.pnlDiffTop.PerformLayout();
            this.tabLinter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinter)).EndInit();
            this.pnlLinterTop.ResumeLayout(false);
            this.pnlLinterTop.PerformLayout();
            this.tabSync.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSync)).EndInit();
            this.pnlSyncTop.ResumeLayout(false);
            this.pnlSyncTop.PerformLayout();
            this.tabAssist.ResumeLayout(false);
            this.splitAssist.Panel1.ResumeLayout(false);
            this.splitAssist.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitAssist)).EndInit();
            this.splitAssist.ResumeLayout(false);
            this.pnlAssistTop.ResumeLayout(false);
            this.pnlAssistTop.PerformLayout();
            this.grpSnippetMeta.ResumeLayout(false);
            this.grpSnippetMeta.PerformLayout();
            this.grpWebApiGenerator.ResumeLayout(false);
            this.grpWebApiGenerator.PerformLayout();
            this.pnlSnippetPreviewHeader.ResumeLayout(false);
            this.pnlSnippetPreviewHeader.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripButton tsbLoad;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbPublish;
        private System.Windows.Forms.ToolStripButton tsbPublishAll;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbBeautify;
        private System.Windows.Forms.ToolStripButton tsbCompress;
        private System.Windows.Forms.ToolStripButton tsbTogglePreview;
        private System.Windows.Forms.ToolStripButton tsbRunLinter;
        private System.Windows.Forms.ToolStripButton tsbCodingAssist;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripButton tsbExportZip;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripButton tsbLinkedIn;
        private System.Windows.Forms.ToolStripButton tsbSponsor;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.Label lblSolution;
        private System.Windows.Forms.ComboBox cbSolutionFilter;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cbTypeFilter;
        private System.Windows.Forms.CheckBox chkCustomOnly;
        private System.Windows.Forms.CheckBox chkHideSystem;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel pnlCardTotal;
        private System.Windows.Forms.Label lblCardTotalVal;
        private System.Windows.Forms.Label lblCardTotalTitle;
        private System.Windows.Forms.Panel pnlCardSolution;
        private System.Windows.Forms.Label lblCardSolutionVal;
        private System.Windows.Forms.Label lblCardSolutionTitle;
        private System.Windows.Forms.Panel pnlCardDirty;
        private System.Windows.Forms.Label lblCardDirtyVal;
        private System.Windows.Forms.Label lblCardDirtyTitle;
        private System.Windows.Forms.Panel pnlCardLinter;
        private System.Windows.Forms.Label lblCardLinterVal;
        private System.Windows.Forms.Label lblCardLinterTitle;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel pnlTreeContainer;
        private System.Windows.Forms.TreeView tvWebResources;
        private System.Windows.Forms.Panel pnlTreeHeader;
        private System.Windows.Forms.TextBox txtSearchTree;
        private System.Windows.Forms.Label lblSearchTree;
        private System.Windows.Forms.Button btnExpandAll;
        private System.Windows.Forms.Button btnCollapseAll;
        private System.Windows.Forms.TabControl tabControlEditor;
        private System.Windows.Forms.TabPage tabCodeEditor;
        private System.Windows.Forms.SplitContainer splitEditorPreview;
        private System.Windows.Forms.Panel pnlEditorLeft;
        private System.Windows.Forms.RichTextBox txtCodeEditor;
        private System.Windows.Forms.RichTextBox txtLineNumbers;
        private System.Windows.Forms.Panel pnlEditorSubToolbar;
        private System.Windows.Forms.Label lblActiveFilePath;
        private System.Windows.Forms.Label lblActiveFileMeta;
        private System.Windows.Forms.Button btnQuickSnippets;
        private System.Windows.Forms.Button btnQuickAssist;
        private System.Windows.Forms.ContextMenuStrip cmsQuickSnippets;
        private System.Windows.Forms.Panel pnlPreviewRight;
        private System.Windows.Forms.PictureBox picImagePreview;
        private System.Windows.Forms.WebBrowser wbHtmlPreview;
        private System.Windows.Forms.Label lblPreviewHeader;
        private System.Windows.Forms.TabPage tabDiff;
        private System.Windows.Forms.SplitContainer splitDiff;
        private System.Windows.Forms.RichTextBox txtDiffPublished;
        private System.Windows.Forms.Label lblDiffPublishedTitle;
        private System.Windows.Forms.RichTextBox txtDiffWorking;
        private System.Windows.Forms.Label lblDiffWorkingTitle;
        private System.Windows.Forms.Panel pnlDiffTop;
        private System.Windows.Forms.Button btnRevertToPublished;
        private System.Windows.Forms.Label lblDiffSummary;
        private System.Windows.Forms.TabPage tabLinter;
        private System.Windows.Forms.DataGridView dgvLinter;
        private System.Windows.Forms.Panel pnlLinterTop;
        private System.Windows.Forms.Button btnScanAllSolution;
        private System.Windows.Forms.Button btnApplyQuickFix;
        private System.Windows.Forms.Label lblLinterSummary;
        private System.Windows.Forms.TabPage tabAssist;
        private System.Windows.Forms.Panel pnlAssistTop;
        private System.Windows.Forms.Label lblAssistCategory;
        private System.Windows.Forms.ComboBox cboAssistCategory;
        private System.Windows.Forms.Label lblAssistSnippet;
        private System.Windows.Forms.ComboBox cboAssistSnippet;
        private System.Windows.Forms.Button btnInsertSnippet;
        private System.Windows.Forms.Button btnCopySnippet;
        private System.Windows.Forms.Button btnModernizeActive;
        private System.Windows.Forms.SplitContainer splitAssist;
        private System.Windows.Forms.GroupBox grpSnippetMeta;
        private System.Windows.Forms.Label lblSnippetTitle;
        private System.Windows.Forms.TextBox txtSnippetDesc;
        private System.Windows.Forms.LinkLabel lnkSnippetDoc;
        private System.Windows.Forms.GroupBox grpWebApiGenerator;
        private System.Windows.Forms.Label lblAssistEntity;
        private System.Windows.Forms.ComboBox cboAssistEntity;
        private System.Windows.Forms.Label lblAssistOperation;
        private System.Windows.Forms.ComboBox cboAssistOperation;
        private System.Windows.Forms.Label lblAssistColumns;
        private System.Windows.Forms.TextBox txtAssistColumns;
        private System.Windows.Forms.Label lblAssistFilter;
        private System.Windows.Forms.ComboBox cboAssistFilterPreset;
        private System.Windows.Forms.Button btnGenerateWebApi;
        private System.Windows.Forms.Button btnWrapTryCatchInAssist;
        private System.Windows.Forms.Panel pnlSnippetPreviewHeader;
        private System.Windows.Forms.Label lblAssistPreviewTitle;
        private System.Windows.Forms.RichTextBox txtSnippetPreview;
        private System.Windows.Forms.TabPage tabSync;
        private System.Windows.Forms.DataGridView dgvSync;
        private System.Windows.Forms.Panel pnlSyncTop;
        private System.Windows.Forms.Label lblLocalFolder;
        private System.Windows.Forms.TextBox txtLocalFolderPath;
        private System.Windows.Forms.Button btnBrowseLocalFolder;
        private System.Windows.Forms.Button btnScanSync;
        private System.Windows.Forms.Button btnBatchUploadSync;
        private System.Windows.Forms.Button btnBatchExportSync;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
    }
}
