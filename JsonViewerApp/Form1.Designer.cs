namespace JsonViewerApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        topPanel = new Panel();
        btnChooseFolder = new Button();
        txtCurrentPath = new TextBox();
        mainSplit = new SplitContainer();
        folderTree = new TreeView();
        rightSplit = new SplitContainer();
        fileList = new ListView();
        colName = new ColumnHeader();
        colType = new ColumnHeader();
        colSize = new ColumnHeader();
        colModified = new ColumnHeader();
        previewTabs = new TabControl();
        tabTree = new TabPage();
        jsonNodeTree = new TreeView();
        tabText = new TabPage();
        txtJsonPreview = new RichTextBox();
        topPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)rightSplit).BeginInit();
        rightSplit.Panel1.SuspendLayout();
        rightSplit.Panel2.SuspendLayout();
        rightSplit.SuspendLayout();
        previewTabs.SuspendLayout();
        tabTree.SuspendLayout();
        tabText.SuspendLayout();
        SuspendLayout();
        // 
        // topPanel
        // 
        topPanel.Controls.Add(txtCurrentPath);
        topPanel.Controls.Add(btnChooseFolder);
        topPanel.Dock = DockStyle.Top;
        topPanel.Location = new Point(0, 0);
        topPanel.Name = "topPanel";
        topPanel.Padding = new Padding(8);
        topPanel.Size = new Size(1200, 48);
        topPanel.TabIndex = 0;
        // 
        // btnChooseFolder
        // 
        btnChooseFolder.Location = new Point(8, 10);
        btnChooseFolder.Name = "btnChooseFolder";
        btnChooseFolder.Size = new Size(120, 28);
        btnChooseFolder.TabIndex = 0;
        btnChooseFolder.Text = "Choose Folder";
        btnChooseFolder.UseVisualStyleBackColor = true;
        btnChooseFolder.Click += btnChooseFolder_Click;
        // 
        // txtCurrentPath
        // 
        txtCurrentPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtCurrentPath.Location = new Point(136, 12);
        txtCurrentPath.Name = "txtCurrentPath";
        txtCurrentPath.ReadOnly = false;
        txtCurrentPath.Size = new Size(1056, 23);
        txtCurrentPath.TabIndex = 1;
        txtCurrentPath.KeyDown += txtCurrentPath_KeyDown;
        // 
        // mainSplit
        // 
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.Location = new Point(0, 48);
        mainSplit.Name = "mainSplit";
        // 
        // mainSplit.Panel1
        // 
        mainSplit.Panel1.Controls.Add(folderTree);
        // 
        // mainSplit.Panel2
        // 
        mainSplit.Panel2.Controls.Add(rightSplit);
        mainSplit.Size = new Size(1200, 652);
        mainSplit.SplitterDistance = 360;
        mainSplit.TabIndex = 1;
        // 
        // folderTree
        // 
        folderTree.Dock = DockStyle.Fill;
        folderTree.Location = new Point(0, 0);
        folderTree.Name = "folderTree";
        folderTree.Size = new Size(360, 652);
        folderTree.TabIndex = 0;
        folderTree.BeforeExpand += folderTree_BeforeExpand;
        folderTree.AfterSelect += folderTree_AfterSelect;
        // 
        // rightSplit
        // 
        rightSplit.Dock = DockStyle.Fill;
        rightSplit.Location = new Point(0, 0);
        rightSplit.Name = "rightSplit";
        rightSplit.Orientation = Orientation.Horizontal;
        // 
        // rightSplit.Panel1
        // 
        rightSplit.Panel1.Controls.Add(fileList);
        // 
        // rightSplit.Panel2
        // 
        rightSplit.Panel2.Controls.Add(previewTabs);
        rightSplit.Size = new Size(836, 652);
        rightSplit.SplitterDistance = 300;
        rightSplit.TabIndex = 0;
        // 
        // fileList
        // 
        fileList.Columns.AddRange(new ColumnHeader[] { colName, colType, colSize, colModified });
        fileList.Dock = DockStyle.Fill;
        fileList.FullRowSelect = true;
        fileList.Location = new Point(0, 0);
        fileList.MultiSelect = false;
        fileList.Name = "fileList";
        fileList.Size = new Size(836, 300);
        fileList.TabIndex = 0;
        fileList.UseCompatibleStateImageBehavior = false;
        fileList.View = View.Details;
        fileList.DoubleClick += fileList_DoubleClick;
        // 
        // colName
        // 
        colName.Text = "Name";
        colName.Width = 280;
        // 
        // colType
        // 
        colType.Text = "Type";
        colType.Width = 100;
        // 
        // colSize
        // 
        colSize.Text = "Size";
        colSize.Width = 120;
        // 
        // colModified
        // 
        colModified.Text = "Modified";
        colModified.Width = 180;
        // 
        // previewTabs
        // 
        previewTabs.Controls.Add(tabTree);
        previewTabs.Controls.Add(tabText);
        previewTabs.Dock = DockStyle.Fill;
        previewTabs.Location = new Point(0, 0);
        previewTabs.Name = "previewTabs";
        previewTabs.SelectedIndex = 0;
        previewTabs.Size = new Size(836, 348);
        previewTabs.TabIndex = 0;
        // 
        // tabTree
        // 
        tabTree.Controls.Add(jsonNodeTree);
        tabTree.Location = new Point(4, 24);
        tabTree.Name = "tabTree";
        tabTree.Padding = new Padding(3);
        tabTree.Size = new Size(828, 320);
        tabTree.TabIndex = 0;
        tabTree.Text = "Tree";
        tabTree.UseVisualStyleBackColor = true;
        // 
        // jsonNodeTree
        // 
        jsonNodeTree.Dock = DockStyle.Fill;
        jsonNodeTree.Location = new Point(3, 3);
        jsonNodeTree.Name = "jsonNodeTree";
        jsonNodeTree.Size = new Size(822, 314);
        jsonNodeTree.TabIndex = 0;
        // 
        // tabText
        // 
        tabText.Controls.Add(txtJsonPreview);
        tabText.Location = new Point(4, 24);
        tabText.Name = "tabText";
        tabText.Padding = new Padding(3);
        tabText.Size = new Size(828, 320);
        tabText.TabIndex = 1;
        tabText.Text = "Text";
        tabText.UseVisualStyleBackColor = true;
        // 
        // txtJsonPreview
        // 
        txtJsonPreview.BackColor = SystemColors.Window;
        txtJsonPreview.Dock = DockStyle.Fill;
        txtJsonPreview.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point);
        txtJsonPreview.Location = new Point(3, 3);
        txtJsonPreview.Name = "txtJsonPreview";
        txtJsonPreview.ReadOnly = true;
        txtJsonPreview.Size = new Size(822, 314);
        txtJsonPreview.TabIndex = 0;
        txtJsonPreview.Text = "Select a JSON file to view pretty formatted content.";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 700);
        Controls.Add(mainSplit);
        Controls.Add(topPanel);
        MinimumSize = new Size(1000, 620);
        Name = "Form1";
        Text = "JSON Explorer Viewer";
        Load += Form1_Load;
        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        rightSplit.Panel1.ResumeLayout(false);
        rightSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)rightSplit).EndInit();
        rightSplit.ResumeLayout(false);
        previewTabs.ResumeLayout(false);
        tabTree.ResumeLayout(false);
        tabText.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel topPanel;
    private Button btnChooseFolder;
    private TextBox txtCurrentPath;
    private SplitContainer mainSplit;
    private TreeView folderTree;
    private SplitContainer rightSplit;
    private ListView fileList;
    private ColumnHeader colName;
    private ColumnHeader colType;
    private ColumnHeader colSize;
    private ColumnHeader colModified;
    private TabControl previewTabs;
    private TabPage tabTree;
    private TreeView jsonNodeTree;
    private TabPage tabText;
    private RichTextBox txtJsonPreview;
}
