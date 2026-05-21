namespace RetroPcPatternEditor;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuMain = new MenuStrip();
        fileToolStripMenuItem = new ToolStripMenuItem();
        editToolStripMenuItem = new ToolStripMenuItem();
        helpToolStripMenuItem = new ToolStripMenuItem();
        aboutToolStripMenuItem = new ToolStripMenuItem();
        replaceColorToolStripMenuItem = new ToolStripMenuItem();
        editToolStripSeparator1 = new ToolStripSeparator();
        scrollLeftToolStripMenuItem = new ToolStripMenuItem();
        scrollRightToolStripMenuItem = new ToolStripMenuItem();
        scrollUpToolStripMenuItem = new ToolStripMenuItem();
        scrollDownToolStripMenuItem = new ToolStripMenuItem();
        newToolStripMenuItem = new ToolStripMenuItem();
        fileToolStripSeparator = new ToolStripSeparator();
        importToolStripMenuItem = new ToolStripMenuItem();
        importImageToolStripMenuItem = new ToolStripMenuItem();
        importToolStripSeparator = new ToolStripSeparator();
        importActivePatternTextToolStripMenuItem = new ToolStripMenuItem();
        importAllPatternsTextToolStripMenuItem = new ToolStripMenuItem();
        openJsonToolStripMenuItem = new ToolStripMenuItem();
        saveJsonToolStripMenuItem = new ToolStripMenuItem();
        exportToolStripMenuItem = new ToolStripMenuItem();
        exportActivePatternPngToolStripMenuItem = new ToolStripMenuItem();
        exportToolStripSeparator = new ToolStripSeparator();
        exportActivePatternTilesTextToolStripMenuItem = new ToolStripMenuItem();
        exportAllPatternsTilesTextToolStripMenuItem = new ToolStripMenuItem();
        exportToolStripSeparator2 = new ToolStripSeparator();
        exportActivePatternTextToolStripMenuItem = new ToolStripMenuItem();
        exportAllPatternsTextToolStripMenuItem = new ToolStripMenuItem();
        exportToolStripSeparator3 = new ToolStripSeparator();
        delimiterStyleToolStripMenuItem = new ToolStripMenuItem();
        delimiterCurlyToolStripMenuItem = new ToolStripMenuItem();
        delimiterSquareToolStripMenuItem = new ToolStripMenuItem();
        tableRoot = new TableLayoutPanel();
        panelHeader = new TableLayoutPanel();
        lblMachine = new Label();
        cmbMachine = new ComboBox();
        lblPatternSize = new Label();
        cmbPatternSize = new ComboBox();
        lblColorMode = new Label();
        cmbColorMode = new ComboBox();
        chkUseMask = new CheckBox();
        flowEditLayer = new FlowLayoutPanel();
        lblEditLayer = new Label();
        cmbEditLayer = new ComboBox();
        flowTools = new FlowLayoutPanel();
        btnPen = new Button();
        btnEraser = new Button();
        btnClear = new Button();
        btnRotateRight90 = new Button();
        btnRotateLeft90 = new Button();
        btnMirrorLeftRight = new Button();
        btnMirrorTopBottom = new Button();
        btnScrollLeft = new Button();
        btnScrollRight = new Button();
        btnScrollUp = new Button();
        btnScrollDown = new Button();
        btnLine = new Button();
        btnFill = new Button();
        btnPicker = new Button();
        lblCurrentColor = new Label();
        tableContent = new TableLayoutPanel();
        grpPatterns = new GroupBox();
        tablePatterns = new TableLayoutPanel();
        lstPatterns = new ListBox();
        txtPatternName = new TextBox();
        flowPatternActions = new FlowLayoutPanel();
        btnAddPattern = new Button();
        btnDuplicatePattern = new Button();
        btnDeletePattern = new Button();
        tableCenter = new TableLayoutPanel();
        grpEditor = new GroupBox();
        canvasPanel = new DoubleBufferedPanel();
        grpPaletteStrip = new GroupBox();
        flpPalette = new FlowLayoutPanel();
        tableRight = new TableLayoutPanel();
        grpPreview = new GroupBox();
        tablePreview = new TableLayoutPanel();
        previewPanel = new DoubleBufferedPanel();
        lblPreviewZoom = new Label();
        cmbPreviewZoom = new ComboBox();
        grpPaletteEditor = new GroupBox();
        tablePaletteEditor = new TableLayoutPanel();
        lblPaletteSlot = new Label();
        cmbPaletteSlot = new ComboBox();
        lblPalR = new Label();
        nudPalR = new NumericUpDown();
        lblPalG = new Label();
        nudPalG = new NumericUpDown();
        lblPalB = new Label();
        nudPalB = new NumericUpDown();
        pnlSelectedColor = new Panel();
        tabsBottom = new TabControl();
        tabExport = new TabPage();
        tableExport = new TableLayoutPanel();
        txtExport = new TextBox();
        flowExportActions = new FlowLayoutPanel();
        btnCopyExport = new Button();
        btnApplyText = new Button();
        btnRefreshExport = new Button();
        tabNotes = new TabPage();
        txtNotes = new TextBox();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        menuMain.SuspendLayout();
        tableRoot.SuspendLayout();
        panelHeader.SuspendLayout();
        flowTools.SuspendLayout();
        tableContent.SuspendLayout();
        grpPatterns.SuspendLayout();
        tablePatterns.SuspendLayout();
        flowPatternActions.SuspendLayout();
        tableCenter.SuspendLayout();
        grpEditor.SuspendLayout();
        grpPaletteStrip.SuspendLayout();
        tableRight.SuspendLayout();
        grpPreview.SuspendLayout();
        tablePreview.SuspendLayout();
        grpPaletteEditor.SuspendLayout();
        tablePaletteEditor.SuspendLayout();
        tabsBottom.SuspendLayout();
        tabExport.SuspendLayout();
        tableExport.SuspendLayout();
        flowExportActions.SuspendLayout();
        tabNotes.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuMain
        // 
        menuMain.ImageScalingSize = new Size(20, 20);
        menuMain.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
        menuMain.Location = new Point(0, 0);
        menuMain.Name = "menuMain";
        menuMain.Size = new Size(1280, 28);
        menuMain.TabIndex = 2;
        menuMain.Text = "menuMain";
        // 
        // fileToolStripMenuItem
        // 
        fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newToolStripMenuItem, openJsonToolStripMenuItem, saveJsonToolStripMenuItem, fileToolStripSeparator, importToolStripMenuItem, exportToolStripMenuItem });
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Size = new Size(46, 24);
        fileToolStripMenuItem.Text = "File";
        // 
        // editToolStripMenuItem
        // 
        editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { replaceColorToolStripMenuItem, editToolStripSeparator1, scrollLeftToolStripMenuItem, scrollRightToolStripMenuItem, scrollUpToolStripMenuItem, scrollDownToolStripMenuItem });
        editToolStripMenuItem.Name = "editToolStripMenuItem";
        editToolStripMenuItem.Size = new Size(49, 24);
        editToolStripMenuItem.Text = "Edit";
        // 
        // helpToolStripMenuItem
        // 
        helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new Size(55, 24);
        helpToolStripMenuItem.Text = "Help";
        // 
        // aboutToolStripMenuItem
        // 
        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new Size(133, 26);
        aboutToolStripMenuItem.Text = "About";
        aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
        // 
        // replaceColorToolStripMenuItem
        // 
        replaceColorToolStripMenuItem.Name = "replaceColorToolStripMenuItem";
        replaceColorToolStripMenuItem.Size = new Size(224, 26);
        replaceColorToolStripMenuItem.Text = "Replace Color...";
        replaceColorToolStripMenuItem.Click += replaceColorToolStripMenuItem_Click;
        // 
        // editToolStripSeparator1
        // 
        editToolStripSeparator1.Name = "editToolStripSeparator1";
        editToolStripSeparator1.Size = new Size(221, 6);
        // 
        // scrollLeftToolStripMenuItem
        // 
        scrollLeftToolStripMenuItem.Name = "scrollLeftToolStripMenuItem";
        scrollLeftToolStripMenuItem.Size = new Size(224, 26);
        scrollLeftToolStripMenuItem.Text = "Scroll Left";
        scrollLeftToolStripMenuItem.Click += scrollLeftToolStripMenuItem_Click;
        // 
        // scrollRightToolStripMenuItem
        // 
        scrollRightToolStripMenuItem.Name = "scrollRightToolStripMenuItem";
        scrollRightToolStripMenuItem.Size = new Size(224, 26);
        scrollRightToolStripMenuItem.Text = "Scroll Right";
        scrollRightToolStripMenuItem.Click += scrollRightToolStripMenuItem_Click;
        // 
        // scrollUpToolStripMenuItem
        // 
        scrollUpToolStripMenuItem.Name = "scrollUpToolStripMenuItem";
        scrollUpToolStripMenuItem.Size = new Size(224, 26);
        scrollUpToolStripMenuItem.Text = "Scroll Up";
        scrollUpToolStripMenuItem.Click += scrollUpToolStripMenuItem_Click;
        // 
        // scrollDownToolStripMenuItem
        // 
        scrollDownToolStripMenuItem.Name = "scrollDownToolStripMenuItem";
        scrollDownToolStripMenuItem.Size = new Size(224, 26);
        scrollDownToolStripMenuItem.Text = "Scroll Down";
        scrollDownToolStripMenuItem.Click += scrollDownToolStripMenuItem_Click;
        // 
        // newToolStripMenuItem
        // 
        newToolStripMenuItem.Name = "newToolStripMenuItem";
        newToolStripMenuItem.Size = new Size(224, 26);
        newToolStripMenuItem.Text = "New";
        newToolStripMenuItem.Click += newToolStripMenuItem_Click;
        // 
        // fileToolStripSeparator
        // 
        fileToolStripSeparator.Name = "fileToolStripSeparator";
        fileToolStripSeparator.Size = new Size(221, 6);
        // 
        // importToolStripMenuItem
        // 
        importToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { importImageToolStripMenuItem, importToolStripSeparator, importActivePatternTextToolStripMenuItem, importAllPatternsTextToolStripMenuItem });
        importToolStripMenuItem.Name = "importToolStripMenuItem";
        importToolStripMenuItem.Size = new Size(224, 26);
        importToolStripMenuItem.Text = "Import";
        // 
        // importImageToolStripMenuItem
        // 
        importImageToolStripMenuItem.Name = "importImageToolStripMenuItem";
        importImageToolStripMenuItem.Size = new Size(250, 26);
        importImageToolStripMenuItem.Text = "Import Image...";
        importImageToolStripMenuItem.Click += btnImportImage_Click;
        // 
        // importToolStripSeparator
        // 
        importToolStripSeparator.Name = "importToolStripSeparator";
        importToolStripSeparator.Size = new Size(247, 6);
        // 
        // importActivePatternTextToolStripMenuItem
        // 
        importActivePatternTextToolStripMenuItem.Name = "importActivePatternTextToolStripMenuItem";
        importActivePatternTextToolStripMenuItem.Size = new Size(250, 26);
        importActivePatternTextToolStripMenuItem.Text = "Active Pattern Text...";
        importActivePatternTextToolStripMenuItem.Click += importActivePatternTextToolStripMenuItem_Click;
        // 
        // importAllPatternsTextToolStripMenuItem
        // 
        importAllPatternsTextToolStripMenuItem.Name = "importAllPatternsTextToolStripMenuItem";
        importAllPatternsTextToolStripMenuItem.Size = new Size(250, 26);
        importAllPatternsTextToolStripMenuItem.Text = "All Patterns Text...";
        importAllPatternsTextToolStripMenuItem.Click += importAllPatternsTextToolStripMenuItem_Click;
        // 
        // openJsonToolStripMenuItem
        // 
        openJsonToolStripMenuItem.Name = "openJsonToolStripMenuItem";
        openJsonToolStripMenuItem.Size = new Size(183, 26);
        openJsonToolStripMenuItem.Text = "Open JSON...";
        openJsonToolStripMenuItem.Click += btnLoadJson_Click;
        // 
        // saveJsonToolStripMenuItem
        // 
        saveJsonToolStripMenuItem.Name = "saveJsonToolStripMenuItem";
        saveJsonToolStripMenuItem.Size = new Size(183, 26);
        saveJsonToolStripMenuItem.Text = "Save JSON...";
        saveJsonToolStripMenuItem.Click += btnSaveJson_Click;
        // 
        // exportToolStripMenuItem
        // 
        exportToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exportActivePatternPngToolStripMenuItem, exportToolStripSeparator, exportActivePatternTilesTextToolStripMenuItem, exportAllPatternsTilesTextToolStripMenuItem, exportToolStripSeparator2, exportActivePatternTextToolStripMenuItem, exportAllPatternsTextToolStripMenuItem, exportToolStripSeparator3, delimiterStyleToolStripMenuItem });
        exportToolStripMenuItem.Name = "exportToolStripMenuItem";
        exportToolStripMenuItem.Size = new Size(63, 24);
        exportToolStripMenuItem.Text = "Export";
        // 
        // exportActivePatternPngToolStripMenuItem
        // 
        exportActivePatternPngToolStripMenuItem.Name = "exportActivePatternPngToolStripMenuItem";
        exportActivePatternPngToolStripMenuItem.Size = new Size(250, 26);
        exportActivePatternPngToolStripMenuItem.Text = "Active Pattern PNG...";
        exportActivePatternPngToolStripMenuItem.Click += exportActivePatternPngToolStripMenuItem_Click;
        // 
        // exportToolStripSeparator
        // 
        exportToolStripSeparator.Name = "exportToolStripSeparator";
        exportToolStripSeparator.Size = new Size(247, 6);
        // 
        // exportActivePatternTilesTextToolStripMenuItem
        // 
        exportActivePatternTilesTextToolStripMenuItem.Name = "exportActivePatternTilesTextToolStripMenuItem";
        exportActivePatternTilesTextToolStripMenuItem.Size = new Size(250, 26);
        exportActivePatternTilesTextToolStripMenuItem.Text = "Active Pattern 8x8 Tiles...";
        exportActivePatternTilesTextToolStripMenuItem.Click += exportActivePatternTilesTextToolStripMenuItem_Click;
        // 
        // exportAllPatternsTilesTextToolStripMenuItem
        // 
        exportAllPatternsTilesTextToolStripMenuItem.Name = "exportAllPatternsTilesTextToolStripMenuItem";
        exportAllPatternsTilesTextToolStripMenuItem.Size = new Size(250, 26);
        exportAllPatternsTilesTextToolStripMenuItem.Text = "All Patterns 8x8 Tiles...";
        exportAllPatternsTilesTextToolStripMenuItem.Click += exportAllPatternsTilesTextToolStripMenuItem_Click;
        // 
        // exportToolStripSeparator2
        // 
        exportToolStripSeparator2.Name = "exportToolStripSeparator2";
        exportToolStripSeparator2.Size = new Size(247, 6);
        // 
        // exportActivePatternTextToolStripMenuItem
        // 
        exportActivePatternTextToolStripMenuItem.Name = "exportActivePatternTextToolStripMenuItem";
        exportActivePatternTextToolStripMenuItem.Size = new Size(250, 26);
        exportActivePatternTextToolStripMenuItem.Text = "Active Pattern Text...";
        exportActivePatternTextToolStripMenuItem.Click += exportActivePatternTextToolStripMenuItem_Click;
        // 
        // exportAllPatternsTextToolStripMenuItem
        // 
        exportAllPatternsTextToolStripMenuItem.Name = "exportAllPatternsTextToolStripMenuItem";
        exportAllPatternsTextToolStripMenuItem.Size = new Size(250, 26);
        exportAllPatternsTextToolStripMenuItem.Text = "All Patterns Text...";
        exportAllPatternsTextToolStripMenuItem.Click += exportAllPatternsTextToolStripMenuItem_Click;
        // 
        // exportToolStripSeparator3
        // 
        exportToolStripSeparator3.Name = "exportToolStripSeparator3";
        exportToolStripSeparator3.Size = new Size(247, 6);
        // 
        // delimiterStyleToolStripMenuItem
        // 
        delimiterStyleToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { delimiterCurlyToolStripMenuItem, delimiterSquareToolStripMenuItem });
        delimiterStyleToolStripMenuItem.Name = "delimiterStyleToolStripMenuItem";
        delimiterStyleToolStripMenuItem.Size = new Size(250, 26);
        delimiterStyleToolStripMenuItem.Text = "Delimiter Style";
        // 
        // delimiterCurlyToolStripMenuItem
        // 
        delimiterCurlyToolStripMenuItem.Name = "delimiterCurlyToolStripMenuItem";
        delimiterCurlyToolStripMenuItem.Size = new Size(167, 26);
        delimiterCurlyToolStripMenuItem.Text = "Curly { }";
        delimiterCurlyToolStripMenuItem.Click += delimiterCurlyToolStripMenuItem_Click;
        // 
        // delimiterSquareToolStripMenuItem
        // 
        delimiterSquareToolStripMenuItem.Name = "delimiterSquareToolStripMenuItem";
        delimiterSquareToolStripMenuItem.Size = new Size(167, 26);
        delimiterSquareToolStripMenuItem.Text = "Square [ ]";
        delimiterSquareToolStripMenuItem.Click += delimiterSquareToolStripMenuItem_Click;
        // 
        // tableRoot
        // 
        tableRoot.ColumnCount = 1;
        tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableRoot.Controls.Add(panelHeader, 0, 0);
        tableRoot.Controls.Add(tableContent, 0, 1);
        tableRoot.Controls.Add(tabsBottom, 0, 2);
        tableRoot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tableRoot.Location = new Point(0, 28);
        tableRoot.Margin = new Padding(0);
        tableRoot.Name = "tableRoot";
        tableRoot.RowCount = 3;
        tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 258F));
        tableRoot.Size = new Size(1280, 792);
        tableRoot.TabIndex = 0;
        // 
        // panelHeader
        // 
        panelHeader.ColumnCount = 10;
        panelHeader.ColumnStyles.Add(new ColumnStyle());
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        panelHeader.ColumnStyles.Add(new ColumnStyle());
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        panelHeader.ColumnStyles.Add(new ColumnStyle());
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 156F));
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 178F));
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        panelHeader.Controls.Add(lblMachine, 0, 0);
        panelHeader.Controls.Add(cmbMachine, 1, 0);
        panelHeader.Controls.Add(lblPatternSize, 2, 0);
        panelHeader.Controls.Add(cmbPatternSize, 3, 0);
        panelHeader.Controls.Add(lblColorMode, 4, 0);
        panelHeader.Controls.Add(cmbColorMode, 5, 0);
        panelHeader.Controls.Add(chkUseMask, 6, 0);
        panelHeader.Controls.Add(flowEditLayer, 7, 0);
        panelHeader.Controls.Add(lblCurrentColor, 9, 0);
        panelHeader.Controls.Add(flowTools, 0, 1);
        panelHeader.SetColumnSpan(flowTools, 10);
        panelHeader.Dock = DockStyle.Fill;
        panelHeader.Location = new Point(12, 12);
        panelHeader.Margin = new Padding(12, 12, 12, 6);
        panelHeader.Name = "panelHeader";
        panelHeader.RowCount = 2;
        panelHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        panelHeader.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        panelHeader.Size = new Size(1256, 100);
        panelHeader.TabIndex = 0;
        // 
        // lblMachine
        // 
        lblMachine.Anchor = AnchorStyles.Left;
        lblMachine.AutoSize = true;
        lblMachine.Location = new Point(3, 11);
        lblMachine.Name = "lblMachine";
        lblMachine.Size = new Size(57, 20);
        lblMachine.TabIndex = 0;
        lblMachine.Text = "Machine";
        // 
        // cmbMachine
        // 
        cmbMachine.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbMachine.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMachine.FormattingEnabled = true;
        cmbMachine.Location = new Point(66, 7);
        cmbMachine.Name = "cmbMachine";
        cmbMachine.Size = new Size(134, 28);
        cmbMachine.TabIndex = 1;
        cmbMachine.SelectedIndexChanged += cmbMachine_SelectedIndexChanged;
        // 
        // lblPatternSize
        // 
        lblPatternSize.Anchor = AnchorStyles.Left;
        lblPatternSize.AutoSize = true;
        lblPatternSize.Location = new Point(206, 11);
        lblPatternSize.Name = "lblPatternSize";
        lblPatternSize.Size = new Size(81, 20);
        lblPatternSize.TabIndex = 2;
        lblPatternSize.Text = "Pattern Size";
        // 
        // cmbPatternSize
        // 
        cmbPatternSize.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbPatternSize.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatternSize.FormattingEnabled = true;
        cmbPatternSize.Location = new Point(293, 7);
        cmbPatternSize.Name = "cmbPatternSize";
        cmbPatternSize.Size = new Size(134, 28);
        cmbPatternSize.TabIndex = 3;
        cmbPatternSize.SelectedIndexChanged += cmbPatternSize_SelectedIndexChanged;
        // 
        // lblColorMode
        // 
        lblColorMode.Anchor = AnchorStyles.Left;
        lblColorMode.AutoSize = true;
        lblColorMode.Location = new Point(433, 11);
        lblColorMode.Name = "lblColorMode";
        lblColorMode.Size = new Size(77, 20);
        lblColorMode.TabIndex = 4;
        lblColorMode.Text = "Color Mode";
        // 
        // cmbColorMode
        // 
        cmbColorMode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbColorMode.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbColorMode.FormattingEnabled = true;
        cmbColorMode.Location = new Point(516, 7);
        cmbColorMode.Name = "cmbColorMode";
        cmbColorMode.Size = new Size(150, 28);
        cmbColorMode.TabIndex = 5;
        cmbColorMode.SelectedIndexChanged += cmbColorMode_SelectedIndexChanged;
        // 
        // chkUseMask
        // 
        chkUseMask.Anchor = AnchorStyles.Left;
        chkUseMask.AutoSize = true;
        chkUseMask.Checked = true;
        chkUseMask.CheckState = CheckState.Checked;
        chkUseMask.Location = new Point(603, 10);
        chkUseMask.Margin = new Padding(3, 3, 0, 3);
        chkUseMask.Name = "chkUseMask";
        chkUseMask.Size = new Size(95, 24);
        chkUseMask.TabIndex = 6;
        chkUseMask.Text = "Use Mask";
        chkUseMask.UseVisualStyleBackColor = true;
        chkUseMask.CheckedChanged += chkUseMask_CheckedChanged;
        // 
        // flowEditLayer
        // 
        flowEditLayer.Anchor = AnchorStyles.Left;
        flowEditLayer.AutoSize = true;
        flowEditLayer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flowEditLayer.Controls.Add(lblEditLayer);
        flowEditLayer.Controls.Add(cmbEditLayer);
        flowEditLayer.Location = new Point(715, 5);
        flowEditLayer.Margin = new Padding(0);
        flowEditLayer.Name = "flowEditLayer";
        flowEditLayer.Size = new Size(176, 32);
        flowEditLayer.TabIndex = 11;
        flowEditLayer.WrapContents = false;
        // 
        // lblEditLayer
        // 
        lblEditLayer.Anchor = AnchorStyles.Left;
        lblEditLayer.AutoSize = true;
        lblEditLayer.Location = new Point(3, 6);
        lblEditLayer.Name = "lblEditLayer";
        lblEditLayer.Size = new Size(70, 20);
        lblEditLayer.TabIndex = 0;
        lblEditLayer.Text = "Edit Layer";
        // 
        // cmbEditLayer
        // 
        cmbEditLayer.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEditLayer.FormattingEnabled = true;
        cmbEditLayer.Location = new Point(79, 2);
        cmbEditLayer.Margin = new Padding(3, 2, 3, 2);
        cmbEditLayer.Name = "cmbEditLayer";
        cmbEditLayer.Size = new Size(94, 28);
        cmbEditLayer.TabIndex = 1;
        cmbEditLayer.SelectedIndexChanged += cmbEditLayer_SelectedIndexChanged;
        // 
        // lblCurrentColor
        // 
        lblCurrentColor.Anchor = AnchorStyles.Right;
        lblCurrentColor.AutoSize = true;
        lblCurrentColor.Location = new Point(1127, 11);
        lblCurrentColor.Name = "lblCurrentColor";
        lblCurrentColor.Size = new Size(126, 20);
        lblCurrentColor.TabIndex = 12;
        lblCurrentColor.Text = "Current: Color 0";
        // 
        // flowTools
        // 
        flowTools.Controls.Add(btnPen);
        flowTools.Controls.Add(btnEraser);
        flowTools.Controls.Add(btnPicker);
        flowTools.Controls.Add(btnClear);
        flowTools.Controls.Add(btnRotateRight90);
        flowTools.Controls.Add(btnRotateLeft90);
        flowTools.Controls.Add(btnMirrorLeftRight);
        flowTools.Controls.Add(btnMirrorTopBottom);
        flowTools.Controls.Add(btnScrollLeft);
        flowTools.Controls.Add(btnScrollRight);
        flowTools.Controls.Add(btnScrollUp);
        flowTools.Controls.Add(btnScrollDown);
        flowTools.Controls.Add(btnLine);
        flowTools.Controls.Add(btnFill);
        flowTools.Dock = DockStyle.Fill;
        flowTools.Location = new Point(0, 42);
        flowTools.Margin = new Padding(0);
        flowTools.Name = "flowTools";
        flowTools.Size = new Size(1256, 58);
        flowTools.TabIndex = 11;
        flowTools.WrapContents = false;
        // 
        // btnPen
        // 
        btnPen.Location = new Point(3, 8);
        btnPen.Margin = new Padding(3, 8, 3, 3);
        btnPen.Name = "btnPen";
        btnPen.Size = new Size(80, 34);
        btnPen.TabIndex = 0;
        btnPen.Text = "Pen";
        btnPen.UseVisualStyleBackColor = true;
        btnPen.Click += btnPen_Click;
        // 
        // btnEraser
        // 
        btnEraser.Location = new Point(89, 8);
        btnEraser.Margin = new Padding(3, 8, 3, 3);
        btnEraser.Name = "btnEraser";
        btnEraser.Size = new Size(80, 34);
        btnEraser.TabIndex = 1;
        btnEraser.Text = "Eraser";
        btnEraser.UseVisualStyleBackColor = true;
        btnEraser.Click += btnEraser_Click;
        // 
        // btnClear
        // 
        btnClear.Location = new Point(175, 8);
        btnClear.Margin = new Padding(3, 8, 3, 3);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(92, 34);
        btnClear.TabIndex = 2;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        // 
        // btnRotateRight90
        // 
        btnRotateRight90.Location = new Point(273, 8);
        btnRotateRight90.Margin = new Padding(3, 8, 3, 3);
        btnRotateRight90.Name = "btnRotateRight90";
        btnRotateRight90.Size = new Size(92, 34);
        btnRotateRight90.TabIndex = 3;
        btnRotateRight90.Text = "Rot R90";
        btnRotateRight90.UseVisualStyleBackColor = true;
        btnRotateRight90.Click += btnRotateRight90_Click;
        // 
        // btnRotateLeft90
        // 
        btnRotateLeft90.Location = new Point(371, 8);
        btnRotateLeft90.Margin = new Padding(3, 8, 3, 3);
        btnRotateLeft90.Name = "btnRotateLeft90";
        btnRotateLeft90.Size = new Size(92, 34);
        btnRotateLeft90.TabIndex = 4;
        btnRotateLeft90.Text = "Rot L90";
        btnRotateLeft90.UseVisualStyleBackColor = true;
        btnRotateLeft90.Click += btnRotateLeft90_Click;
        // 
        // btnMirrorLeftRight
        // 
        btnMirrorLeftRight.Location = new Point(469, 8);
        btnMirrorLeftRight.Margin = new Padding(3, 8, 3, 3);
        btnMirrorLeftRight.Name = "btnMirrorLeftRight";
        btnMirrorLeftRight.Size = new Size(118, 34);
        btnMirrorLeftRight.TabIndex = 5;
        btnMirrorLeftRight.Text = "Mirror L->R";
        btnMirrorLeftRight.UseVisualStyleBackColor = true;
        btnMirrorLeftRight.Click += btnMirrorLeftRight_Click;
        // 
        // btnMirrorTopBottom
        // 
        btnMirrorTopBottom.Location = new Point(593, 8);
        btnMirrorTopBottom.Margin = new Padding(3, 8, 3, 3);
        btnMirrorTopBottom.Name = "btnMirrorTopBottom";
        btnMirrorTopBottom.Size = new Size(118, 34);
        btnMirrorTopBottom.TabIndex = 6;
        btnMirrorTopBottom.Text = "Mirror T->B";
        btnMirrorTopBottom.UseVisualStyleBackColor = true;
        btnMirrorTopBottom.Click += btnMirrorTopBottom_Click;
        // 
        // btnScrollLeft
        // 
        btnScrollLeft.Location = new Point(717, 8);
        btnScrollLeft.Margin = new Padding(3, 8, 3, 3);
        btnScrollLeft.Name = "btnScrollLeft";
        btnScrollLeft.Size = new Size(40, 34);
        btnScrollLeft.TabIndex = 7;
        btnScrollLeft.Text = "←";
        btnScrollLeft.UseVisualStyleBackColor = true;
        btnScrollLeft.Click += scrollLeftToolStripMenuItem_Click;
        // 
        // btnScrollRight
        // 
        btnScrollRight.Location = new Point(763, 8);
        btnScrollRight.Margin = new Padding(3, 8, 3, 3);
        btnScrollRight.Name = "btnScrollRight";
        btnScrollRight.Size = new Size(40, 34);
        btnScrollRight.TabIndex = 8;
        btnScrollRight.Text = "→";
        btnScrollRight.UseVisualStyleBackColor = true;
        btnScrollRight.Click += scrollRightToolStripMenuItem_Click;
        // 
        // btnScrollUp
        // 
        btnScrollUp.Location = new Point(809, 8);
        btnScrollUp.Margin = new Padding(3, 8, 3, 3);
        btnScrollUp.Name = "btnScrollUp";
        btnScrollUp.Size = new Size(40, 34);
        btnScrollUp.TabIndex = 9;
        btnScrollUp.Text = "↑";
        btnScrollUp.UseVisualStyleBackColor = true;
        btnScrollUp.Click += scrollUpToolStripMenuItem_Click;
        // 
        // btnScrollDown
        // 
        btnScrollDown.Location = new Point(855, 8);
        btnScrollDown.Margin = new Padding(3, 8, 3, 3);
        btnScrollDown.Name = "btnScrollDown";
        btnScrollDown.Size = new Size(40, 34);
        btnScrollDown.TabIndex = 10;
        btnScrollDown.Text = "↓";
        btnScrollDown.UseVisualStyleBackColor = true;
        btnScrollDown.Click += scrollDownToolStripMenuItem_Click;
        // 
        // btnLine
        // 
        btnLine.Location = new Point(901, 8);
        btnLine.Margin = new Padding(3, 8, 3, 3);
        btnLine.Name = "btnLine";
        btnLine.Size = new Size(80, 34);
        btnLine.TabIndex = 11;
        btnLine.Text = "Line";
        btnLine.UseVisualStyleBackColor = true;
        btnLine.Click += btnLine_Click;
        // 
        // btnFill
        // 
        btnFill.Location = new Point(987, 8);
        btnFill.Margin = new Padding(3, 8, 3, 3);
        btnFill.Name = "btnFill";
        btnFill.Size = new Size(80, 34);
        btnFill.TabIndex = 12;
        btnFill.Text = "Fill";
        btnFill.UseVisualStyleBackColor = true;
        btnFill.Click += btnFill_Click;
        // 
        // btnPicker
        // 
        btnPicker.Location = new Point(175, 8);
        btnPicker.Margin = new Padding(3, 8, 3, 3);
        btnPicker.Name = "btnPicker";
        btnPicker.Size = new Size(80, 34);
        btnPicker.TabIndex = 2;
        btnPicker.Text = "Picker";
        btnPicker.UseVisualStyleBackColor = true;
        btnPicker.Click += btnPicker_Click;
        // 
        // tableContent
        // 
        tableContent.ColumnCount = 3;
        tableContent.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
        tableContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableContent.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
        tableContent.Controls.Add(grpPatterns, 0, 0);
        tableContent.Controls.Add(tableCenter, 1, 0);
        tableContent.Controls.Add(tableRight, 2, 0);
        tableContent.Dock = DockStyle.Fill;
        tableContent.Location = new Point(12, 124);
        tableContent.Margin = new Padding(12, 6, 12, 6);
        tableContent.Name = "tableContent";
        tableContent.RowCount = 1;
        tableContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableContent.Size = new Size(1256, 470);
        tableContent.TabIndex = 1;
        // 
        // grpPatterns
        // 
        grpPatterns.Controls.Add(tablePatterns);
        grpPatterns.Dock = DockStyle.Fill;
        grpPatterns.Location = new Point(3, 3);
        grpPatterns.Name = "grpPatterns";
        grpPatterns.Size = new Size(224, 464);
        grpPatterns.TabIndex = 0;
        grpPatterns.TabStop = false;
        grpPatterns.Text = "Pattern Set";
        // 
        // tablePatterns
        // 
        tablePatterns.ColumnCount = 1;
        tablePatterns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablePatterns.Controls.Add(lstPatterns, 0, 0);
        tablePatterns.Controls.Add(txtPatternName, 0, 1);
        tablePatterns.Controls.Add(flowPatternActions, 0, 2);
        tablePatterns.Dock = DockStyle.Fill;
        tablePatterns.Location = new Point(3, 23);
        tablePatterns.Name = "tablePatterns";
        tablePatterns.RowCount = 3;
        tablePatterns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablePatterns.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tablePatterns.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tablePatterns.Size = new Size(218, 438);
        tablePatterns.TabIndex = 0;
        // 
        // lstPatterns
        // 
        lstPatterns.Dock = DockStyle.Fill;
        lstPatterns.FormattingEnabled = true;
        lstPatterns.Location = new Point(3, 3);
        lstPatterns.Name = "lstPatterns";
        lstPatterns.Size = new Size(212, 356);
        lstPatterns.TabIndex = 0;
        lstPatterns.SelectedIndexChanged += lstPatterns_SelectedIndexChanged;
        // 
        // txtPatternName
        // 
        txtPatternName.Dock = DockStyle.Fill;
        txtPatternName.Location = new Point(3, 397);
        txtPatternName.Margin = new Padding(3, 4, 3, 3);
        txtPatternName.Name = "txtPatternName";
        txtPatternName.Size = new Size(212, 27);
        txtPatternName.TabIndex = 1;
        txtPatternName.Leave += txtPatternName_Leave;
        txtPatternName.KeyDown += txtPatternName_KeyDown;
        // 
        // flowPatternActions
        // 
        flowPatternActions.Controls.Add(btnAddPattern);
        flowPatternActions.Controls.Add(btnDuplicatePattern);
        flowPatternActions.Controls.Add(btnDeletePattern);
        flowPatternActions.Dock = DockStyle.Fill;
        flowPatternActions.Location = new Point(0, 430);
        flowPatternActions.Margin = new Padding(0);
        flowPatternActions.Name = "flowPatternActions";
        flowPatternActions.Size = new Size(218, 42);
        flowPatternActions.TabIndex = 2;
        flowPatternActions.WrapContents = false;
        // 
        // btnAddPattern
        // 
        btnAddPattern.Location = new Point(3, 5);
        btnAddPattern.Margin = new Padding(3, 5, 3, 3);
        btnAddPattern.Name = "btnAddPattern";
        btnAddPattern.Size = new Size(64, 30);
        btnAddPattern.TabIndex = 0;
        btnAddPattern.Text = "Add";
        btnAddPattern.UseVisualStyleBackColor = true;
        btnAddPattern.Click += btnAddPattern_Click;
        // 
        // btnDuplicatePattern
        // 
        btnDuplicatePattern.Location = new Point(73, 5);
        btnDuplicatePattern.Margin = new Padding(3, 5, 3, 3);
        btnDuplicatePattern.Name = "btnDuplicatePattern";
        btnDuplicatePattern.Size = new Size(78, 30);
        btnDuplicatePattern.TabIndex = 1;
        btnDuplicatePattern.Text = "Duplicate";
        btnDuplicatePattern.UseVisualStyleBackColor = true;
        btnDuplicatePattern.Click += btnDuplicatePattern_Click;
        // 
        // btnDeletePattern
        // 
        btnDeletePattern.Location = new Point(157, 5);
        btnDeletePattern.Margin = new Padding(3, 5, 3, 3);
        btnDeletePattern.Name = "btnDeletePattern";
        btnDeletePattern.Size = new Size(58, 30);
        btnDeletePattern.TabIndex = 2;
        btnDeletePattern.Text = "Delete";
        btnDeletePattern.UseVisualStyleBackColor = true;
        btnDeletePattern.Click += btnDeletePattern_Click;
        // 
        // tableCenter
        // 
        tableCenter.ColumnCount = 1;
        tableCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableCenter.Controls.Add(grpEditor, 0, 0);
        tableCenter.Controls.Add(grpPaletteStrip, 0, 1);
        tableCenter.Dock = DockStyle.Fill;
        tableCenter.Location = new Point(233, 3);
        tableCenter.Name = "tableCenter";
        tableCenter.RowCount = 2;
        tableCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableCenter.RowStyles.Add(new RowStyle(SizeType.Absolute, 106F));
        tableCenter.Size = new Size(690, 464);
        tableCenter.TabIndex = 1;
        // 
        // grpEditor
        // 
        grpEditor.Controls.Add(canvasPanel);
        grpEditor.Dock = DockStyle.Fill;
        grpEditor.Location = new Point(3, 3);
        grpEditor.Name = "grpEditor";
        grpEditor.Size = new Size(684, 344);
        grpEditor.TabIndex = 0;
        grpEditor.TabStop = false;
        grpEditor.Text = "Editor";
        // 
        // canvasPanel
        // 
        canvasPanel.BackColor = Color.White;
        canvasPanel.Dock = DockStyle.Fill;
        canvasPanel.Location = new Point(3, 23);
        canvasPanel.Name = "canvasPanel";
        canvasPanel.Size = new Size(678, 338);
        canvasPanel.TabIndex = 0;
        canvasPanel.Paint += canvasPanel_Paint;
        canvasPanel.MouseDown += canvasPanel_MouseDown;
        canvasPanel.MouseMove += canvasPanel_MouseMove;
        canvasPanel.MouseUp += canvasPanel_MouseUp;
        // 
        // grpPaletteStrip
        // 
        grpPaletteStrip.Controls.Add(flpPalette);
        grpPaletteStrip.Dock = DockStyle.Fill;
        grpPaletteStrip.Location = new Point(3, 353);
        grpPaletteStrip.Name = "grpPaletteStrip";
        grpPaletteStrip.Size = new Size(684, 114);
        grpPaletteStrip.TabIndex = 1;
        grpPaletteStrip.TabStop = false;
        grpPaletteStrip.Text = "Palette";
        // 
        // flpPalette
        // 
        flpPalette.AutoScroll = true;
        flpPalette.Dock = DockStyle.Fill;
        flpPalette.Location = new Point(3, 23);
        flpPalette.Name = "flpPalette";
        flpPalette.Padding = new Padding(8);
        flpPalette.Size = new Size(678, 88);
        flpPalette.TabIndex = 0;
        flpPalette.WrapContents = false;
        // 
        // tableRight
        // 
        tableRight.ColumnCount = 1;
        tableRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableRight.Controls.Add(grpPreview, 0, 0);
        tableRight.Controls.Add(grpPaletteEditor, 0, 1);
        tableRight.Dock = DockStyle.Fill;
        tableRight.Location = new Point(929, 3);
        tableRight.Name = "tableRight";
        tableRight.RowCount = 2;
        tableRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 178F));
        tableRight.Size = new Size(324, 464);
        tableRight.TabIndex = 2;
        // 
        // grpPreview
        // 
        grpPreview.Controls.Add(tablePreview);
        grpPreview.Dock = DockStyle.Fill;
        grpPreview.Location = new Point(3, 3);
        grpPreview.Name = "grpPreview";
        grpPreview.Size = new Size(318, 280);
        grpPreview.TabIndex = 0;
        grpPreview.TabStop = false;
        grpPreview.Text = "Preview";
        // 
        // tablePreview
        // 
        tablePreview.ColumnCount = 2;
        tablePreview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablePreview.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        tablePreview.Controls.Add(previewPanel, 0, 1);
        tablePreview.Controls.Add(lblPreviewZoom, 0, 0);
        tablePreview.Controls.Add(cmbPreviewZoom, 1, 0);
        tablePreview.Dock = DockStyle.Fill;
        tablePreview.Location = new Point(3, 23);
        tablePreview.Name = "tablePreview";
        tablePreview.RowCount = 2;
        tablePreview.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        tablePreview.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablePreview.Size = new Size(312, 254);
        tablePreview.TabIndex = 0;
        tablePreview.SetColumnSpan(previewPanel, 2);
        // 
        // previewPanel
        // 
        previewPanel.BackColor = Color.White;
        previewPanel.Dock = DockStyle.Fill;
        previewPanel.Location = new Point(3, 39);
        previewPanel.Name = "previewPanel";
        previewPanel.Size = new Size(306, 212);
        previewPanel.TabIndex = 0;
        previewPanel.Paint += previewPanel_Paint;
        // 
        // lblPreviewZoom
        // 
        lblPreviewZoom.Anchor = AnchorStyles.Left;
        lblPreviewZoom.AutoSize = true;
        lblPreviewZoom.Location = new Point(3, 8);
        lblPreviewZoom.Name = "lblPreviewZoom";
        lblPreviewZoom.Size = new Size(84, 20);
        lblPreviewZoom.TabIndex = 1;
        lblPreviewZoom.Text = "Preview Size";
        // 
        // cmbPreviewZoom
        // 
        cmbPreviewZoom.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbPreviewZoom.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPreviewZoom.FormattingEnabled = true;
        cmbPreviewZoom.Location = new Point(227, 4);
        cmbPreviewZoom.Name = "cmbPreviewZoom";
        cmbPreviewZoom.Size = new Size(82, 28);
        cmbPreviewZoom.TabIndex = 2;
        cmbPreviewZoom.SelectedIndexChanged += cmbPreviewZoom_SelectedIndexChanged;
        // 
        // grpPaletteEditor
        // 
        grpPaletteEditor.Controls.Add(tablePaletteEditor);
        grpPaletteEditor.Dock = DockStyle.Fill;
        grpPaletteEditor.Location = new Point(3, 289);
        grpPaletteEditor.Name = "grpPaletteEditor";
        grpPaletteEditor.Size = new Size(318, 172);
        grpPaletteEditor.TabIndex = 1;
        grpPaletteEditor.TabStop = false;
        grpPaletteEditor.Text = "4096 Palette Editor";
        // 
        // tablePaletteEditor
        // 
        tablePaletteEditor.ColumnCount = 2;
        tablePaletteEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tablePaletteEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablePaletteEditor.Controls.Add(lblPaletteSlot, 0, 0);
        tablePaletteEditor.Controls.Add(cmbPaletteSlot, 1, 0);
        tablePaletteEditor.Controls.Add(lblPalR, 0, 1);
        tablePaletteEditor.Controls.Add(nudPalR, 1, 1);
        tablePaletteEditor.Controls.Add(lblPalG, 0, 2);
        tablePaletteEditor.Controls.Add(nudPalG, 1, 2);
        tablePaletteEditor.Controls.Add(lblPalB, 0, 3);
        tablePaletteEditor.Controls.Add(nudPalB, 1, 3);
        tablePaletteEditor.Controls.Add(pnlSelectedColor, 0, 4);
        tablePaletteEditor.Dock = DockStyle.Fill;
        tablePaletteEditor.Location = new Point(3, 23);
        tablePaletteEditor.Name = "tablePaletteEditor";
        tablePaletteEditor.RowCount = 5;
        tablePaletteEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tablePaletteEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tablePaletteEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tablePaletteEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tablePaletteEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tablePaletteEditor.Size = new Size(312, 146);
        tablePaletteEditor.TabIndex = 0;
        tablePaletteEditor.SetColumnSpan(pnlSelectedColor, 2);
        // 
        // lblPaletteSlot
        // 
        lblPaletteSlot.Anchor = AnchorStyles.Left;
        lblPaletteSlot.AutoSize = true;
        lblPaletteSlot.Location = new Point(3, 5);
        lblPaletteSlot.Name = "lblPaletteSlot";
        lblPaletteSlot.Size = new Size(84, 20);
        lblPaletteSlot.TabIndex = 0;
        lblPaletteSlot.Text = "Palette Slot";
        // 
        // cmbPaletteSlot
        // 
        cmbPaletteSlot.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbPaletteSlot.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaletteSlot.FormattingEnabled = true;
        cmbPaletteSlot.Location = new Point(113, 3);
        cmbPaletteSlot.Name = "cmbPaletteSlot";
        cmbPaletteSlot.Size = new Size(196, 28);
        cmbPaletteSlot.TabIndex = 1;
        cmbPaletteSlot.SelectedIndexChanged += cmbPaletteSlot_SelectedIndexChanged;
        // 
        // lblPalR
        // 
        lblPalR.Anchor = AnchorStyles.Left;
        lblPalR.AutoSize = true;
        lblPalR.Location = new Point(3, 35);
        lblPalR.Name = "lblPalR";
        lblPalR.Size = new Size(70, 20);
        lblPalR.TabIndex = 2;
        lblPalR.Text = "R (0..15)";
        // 
        // nudPalR
        // 
        nudPalR.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudPalR.Location = new Point(113, 33);
        nudPalR.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
        nudPalR.Name = "nudPalR";
        nudPalR.Size = new Size(196, 27);
        nudPalR.TabIndex = 3;
        nudPalR.ValueChanged += nudPalRgb_ValueChanged;
        // 
        // lblPalG
        // 
        lblPalG.Anchor = AnchorStyles.Left;
        lblPalG.AutoSize = true;
        lblPalG.Location = new Point(3, 65);
        lblPalG.Name = "lblPalG";
        lblPalG.Size = new Size(71, 20);
        lblPalG.TabIndex = 4;
        lblPalG.Text = "G (0..15)";
        // 
        // nudPalG
        // 
        nudPalG.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudPalG.Location = new Point(113, 63);
        nudPalG.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
        nudPalG.Name = "nudPalG";
        nudPalG.Size = new Size(196, 27);
        nudPalG.TabIndex = 5;
        nudPalG.ValueChanged += nudPalRgb_ValueChanged;
        // 
        // lblPalB
        // 
        lblPalB.Anchor = AnchorStyles.Left;
        lblPalB.AutoSize = true;
        lblPalB.Location = new Point(3, 95);
        lblPalB.Name = "lblPalB";
        lblPalB.Size = new Size(70, 20);
        lblPalB.TabIndex = 6;
        lblPalB.Text = "B (0..15)";
        // 
        // nudPalB
        // 
        nudPalB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudPalB.Location = new Point(113, 93);
        nudPalB.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
        nudPalB.Name = "nudPalB";
        nudPalB.Size = new Size(196, 27);
        nudPalB.TabIndex = 7;
        nudPalB.ValueChanged += nudPalRgb_ValueChanged;
        // 
        // pnlSelectedColor
        // 
        pnlSelectedColor.BorderStyle = BorderStyle.FixedSingle;
        pnlSelectedColor.Dock = DockStyle.Fill;
        pnlSelectedColor.Location = new Point(3, 123);
        pnlSelectedColor.Name = "pnlSelectedColor";
        pnlSelectedColor.Size = new Size(306, 20);
        pnlSelectedColor.TabIndex = 8;
        // 
        // tabsBottom
        // 
        tabsBottom.Controls.Add(tabExport);
        tabsBottom.Controls.Add(tabNotes);
        tabsBottom.Dock = DockStyle.Fill;
        tabsBottom.Location = new Point(12, 606);
        tabsBottom.Margin = new Padding(12, 6, 12, 12);
        tabsBottom.Name = "tabsBottom";
        tabsBottom.SelectedIndex = 0;
        tabsBottom.Size = new Size(1256, 202);
        tabsBottom.TabIndex = 2;
        // 
        // tabExport
        // 
        tabExport.Controls.Add(tableExport);
        tabExport.Location = new Point(4, 29);
        tabExport.Name = "tabExport";
        tabExport.Padding = new Padding(3);
        tabExport.Size = new Size(1248, 169);
        tabExport.TabIndex = 0;
        tabExport.Text = "Text Export";
        tabExport.UseVisualStyleBackColor = true;
        // 
        // tableExport
        // 
        tableExport.ColumnCount = 1;
        tableExport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableExport.Controls.Add(txtExport, 0, 0);
        tableExport.Controls.Add(flowExportActions, 0, 1);
        tableExport.Dock = DockStyle.Fill;
        tableExport.Location = new Point(3, 3);
        tableExport.Name = "tableExport";
        tableExport.RowCount = 2;
        tableExport.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableExport.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tableExport.Size = new Size(1242, 163);
        tableExport.TabIndex = 0;
        // 
        // txtExport
        // 
        txtExport.Dock = DockStyle.Fill;
        txtExport.Font = new Font("Consolas", 10F);
        txtExport.Location = new Point(3, 3);
        txtExport.Multiline = true;
        txtExport.Name = "txtExport";
        txtExport.ReadOnly = false;
        txtExport.ScrollBars = ScrollBars.Both;
        txtExport.Size = new Size(1236, 117);
        txtExport.TabIndex = 0;
        txtExport.WordWrap = false;
        // 
        // flowExportActions
        // 
        flowExportActions.Controls.Add(btnCopyExport);
        flowExportActions.Controls.Add(btnApplyText);
        flowExportActions.Controls.Add(btnRefreshExport);
        flowExportActions.Dock = DockStyle.Fill;
        flowExportActions.FlowDirection = FlowDirection.RightToLeft;
        flowExportActions.Location = new Point(0, 123);
        flowExportActions.Margin = new Padding(0);
        flowExportActions.Name = "flowExportActions";
        flowExportActions.Size = new Size(1242, 40);
        flowExportActions.TabIndex = 1;
        // 
        // btnCopyExport
        // 
        btnCopyExport.Location = new Point(1150, 5);
        btnCopyExport.Margin = new Padding(3, 5, 12, 3);
        btnCopyExport.Name = "btnCopyExport";
        btnCopyExport.Size = new Size(80, 30);
        btnCopyExport.TabIndex = 0;
        btnCopyExport.Text = "Copy";
        btnCopyExport.UseVisualStyleBackColor = true;
        btnCopyExport.Click += btnCopyExport_Click;
        // 
        // btnApplyText
        // 
        btnApplyText.Location = new Point(1046, 5);
        btnApplyText.Margin = new Padding(3, 5, 12, 3);
        btnApplyText.Name = "btnApplyText";
        btnApplyText.Size = new Size(92, 30);
        btnApplyText.TabIndex = 1;
        btnApplyText.Text = "Apply Text";
        btnApplyText.UseVisualStyleBackColor = true;
        btnApplyText.Click += btnApplyText_Click;
        // 
        // btnRefreshExport
        // 
        btnRefreshExport.Location = new Point(948, 5);
        btnRefreshExport.Margin = new Padding(3, 5, 12, 3);
        btnRefreshExport.Name = "btnRefreshExport";
        btnRefreshExport.Size = new Size(86, 30);
        btnRefreshExport.TabIndex = 2;
        btnRefreshExport.Text = "Refresh";
        btnRefreshExport.UseVisualStyleBackColor = true;
        btnRefreshExport.Click += btnRefreshExport_Click;
        // 
        // tabNotes
        // 
        tabNotes.Controls.Add(txtNotes);
        tabNotes.Location = new Point(4, 29);
        tabNotes.Name = "tabNotes";
        tabNotes.Padding = new Padding(3);
        tabNotes.Size = new Size(1248, 169);
        tabNotes.TabIndex = 1;
        tabNotes.Text = "Notes";
        tabNotes.UseVisualStyleBackColor = true;
        // 
        // txtNotes
        // 
        txtNotes.Dock = DockStyle.Fill;
        txtNotes.Location = new Point(3, 3);
        txtNotes.Multiline = true;
        txtNotes.Name = "txtNotes";
        txtNotes.ReadOnly = true;
        txtNotes.ScrollBars = ScrollBars.Vertical;
        txtNotes.Size = new Size(1242, 163);
        txtNotes.TabIndex = 0;
        // 
        // statusStrip
        // 
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 820);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1280, 26);
        statusStrip.TabIndex = 1;
        // 
        // statusLabel
        // 
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(48, 20);
        statusLabel.Text = "Ready";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 846);
        Controls.Add(menuMain);
        Controls.Add(tableRoot);
        Controls.Add(statusStrip);
        MainMenuStrip = menuMain;
        MinimumSize = new Size(1140, 760);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "RetroPC Pattern Editor";
        menuMain.ResumeLayout(false);
        menuMain.PerformLayout();
        tableRoot.ResumeLayout(false);
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        flowTools.ResumeLayout(false);
        tableContent.ResumeLayout(false);
        grpPatterns.ResumeLayout(false);
        tablePatterns.ResumeLayout(false);
        flowPatternActions.ResumeLayout(false);
        tableCenter.ResumeLayout(false);
        grpEditor.ResumeLayout(false);
        grpPaletteStrip.ResumeLayout(false);
        tableRight.ResumeLayout(false);
        grpPreview.ResumeLayout(false);
        tablePreview.ResumeLayout(false);
        tablePreview.PerformLayout();
        grpPaletteEditor.ResumeLayout(false);
        tablePaletteEditor.ResumeLayout(false);
        tablePaletteEditor.PerformLayout();
        tabsBottom.ResumeLayout(false);
        tabExport.ResumeLayout(false);
        tableExport.ResumeLayout(false);
        tableExport.PerformLayout();
        flowExportActions.ResumeLayout(false);
        tabNotes.ResumeLayout(false);
        tabNotes.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuMain = null!;
    private ToolStripMenuItem fileToolStripMenuItem = null!;
    private ToolStripMenuItem editToolStripMenuItem = null!;
    private ToolStripMenuItem helpToolStripMenuItem = null!;
    private ToolStripMenuItem aboutToolStripMenuItem = null!;
    private ToolStripMenuItem replaceColorToolStripMenuItem = null!;
    private ToolStripSeparator editToolStripSeparator1 = null!;
    private ToolStripMenuItem scrollLeftToolStripMenuItem = null!;
    private ToolStripMenuItem scrollRightToolStripMenuItem = null!;
    private ToolStripMenuItem scrollUpToolStripMenuItem = null!;
    private ToolStripMenuItem scrollDownToolStripMenuItem = null!;
    private ToolStripMenuItem newToolStripMenuItem = null!;
    private ToolStripSeparator fileToolStripSeparator = null!;
    private ToolStripMenuItem importToolStripMenuItem = null!;
    private ToolStripMenuItem importImageToolStripMenuItem = null!;
    private ToolStripSeparator importToolStripSeparator = null!;
    private ToolStripMenuItem importActivePatternTextToolStripMenuItem = null!;
    private ToolStripMenuItem importAllPatternsTextToolStripMenuItem = null!;
    private ToolStripMenuItem openJsonToolStripMenuItem = null!;
    private ToolStripMenuItem saveJsonToolStripMenuItem = null!;
    private ToolStripMenuItem exportToolStripMenuItem = null!;
    private ToolStripMenuItem exportActivePatternPngToolStripMenuItem = null!;
    private ToolStripSeparator exportToolStripSeparator = null!;
    private ToolStripMenuItem exportActivePatternTilesTextToolStripMenuItem = null!;
    private ToolStripMenuItem exportAllPatternsTilesTextToolStripMenuItem = null!;
    private ToolStripSeparator exportToolStripSeparator2 = null!;
    private ToolStripMenuItem exportActivePatternTextToolStripMenuItem = null!;
    private ToolStripMenuItem exportAllPatternsTextToolStripMenuItem = null!;
    private ToolStripSeparator exportToolStripSeparator3 = null!;
    private ToolStripMenuItem delimiterStyleToolStripMenuItem = null!;
    private ToolStripMenuItem delimiterCurlyToolStripMenuItem = null!;
    private ToolStripMenuItem delimiterSquareToolStripMenuItem = null!;
    private TableLayoutPanel tableRoot = null!;
    private TableLayoutPanel panelHeader = null!;
    private Label lblMachine = null!;
    private ComboBox cmbMachine = null!;
    private Label lblPatternSize = null!;
    private ComboBox cmbPatternSize = null!;
    private Label lblColorMode = null!;
    private ComboBox cmbColorMode = null!;
    private CheckBox chkUseMask = null!;
    private FlowLayoutPanel flowEditLayer = null!;
    private Label lblEditLayer = null!;
    private ComboBox cmbEditLayer = null!;
    private FlowLayoutPanel flowTools = null!;
    private Button btnPen = null!;
    private Button btnEraser = null!;
    private Button btnClear = null!;
    private Button btnRotateRight90 = null!;
    private Button btnRotateLeft90 = null!;
    private Button btnMirrorLeftRight = null!;
    private Button btnMirrorTopBottom = null!;
    private Button btnScrollLeft = null!;
    private Button btnScrollRight = null!;
    private Button btnScrollUp = null!;
    private Button btnScrollDown = null!;
    private Button btnLine = null!;
    private Button btnFill = null!;
    private Button btnPicker = null!;
    private Label lblCurrentColor = null!;
    private TableLayoutPanel tableContent = null!;
    private GroupBox grpPatterns = null!;
    private TableLayoutPanel tablePatterns = null!;
    private ListBox lstPatterns = null!;
    private TextBox txtPatternName = null!;
    private FlowLayoutPanel flowPatternActions = null!;
    private Button btnAddPattern = null!;
    private Button btnDuplicatePattern = null!;
    private Button btnDeletePattern = null!;
    private TableLayoutPanel tableCenter = null!;
    private GroupBox grpEditor = null!;
    private DoubleBufferedPanel canvasPanel = null!;
    private GroupBox grpPaletteStrip = null!;
    private FlowLayoutPanel flpPalette = null!;
    private TableLayoutPanel tableRight = null!;
    private GroupBox grpPreview = null!;
    private TableLayoutPanel tablePreview = null!;
    private DoubleBufferedPanel previewPanel = null!;
    private Label lblPreviewZoom = null!;
    private ComboBox cmbPreviewZoom = null!;
    private GroupBox grpPaletteEditor = null!;
    private TableLayoutPanel tablePaletteEditor = null!;
    private Label lblPaletteSlot = null!;
    private ComboBox cmbPaletteSlot = null!;
    private Label lblPalR = null!;
    private NumericUpDown nudPalR = null!;
    private Label lblPalG = null!;
    private NumericUpDown nudPalG = null!;
    private Label lblPalB = null!;
    private NumericUpDown nudPalB = null!;
    private Panel pnlSelectedColor = null!;
    private TabControl tabsBottom = null!;
    private TabPage tabExport = null!;
    private TableLayoutPanel tableExport = null!;
    private TextBox txtExport = null!;
    private FlowLayoutPanel flowExportActions = null!;
    private Button btnCopyExport = null!;
    private Button btnApplyText = null!;
    private Button btnRefreshExport = null!;
    private TabPage tabNotes = null!;
    private TextBox txtNotes = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;
}
