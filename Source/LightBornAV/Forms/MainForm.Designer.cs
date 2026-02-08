namespace LightBorn.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.metroTabControlMain = new MetroFramework.Controls.MetroTabControl();
            this.metroTabPageMain = new MetroFramework.Controls.MetroTabPage();
            this.metroButtonSaveConfig = new MetroFramework.Controls.MetroButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.metroLabelFeatures = new MetroFramework.Controls.MetroLabel();
            this.metroCheckBoxScarecrow = new MetroFramework.Controls.MetroCheckBox();
            this.metroCheckBoxActivityCleaner = new MetroFramework.Controls.MetroCheckBox();
            this.flowLayoutPanelProtections = new System.Windows.Forms.FlowLayoutPanel();
            this.metroLabelProtection = new MetroFramework.Controls.MetroLabel();
            this.metroCheckBoxProtectStealers = new MetroFramework.Controls.MetroCheckBox();
            this.metroCheckBoxProtectModifications = new MetroFramework.Controls.MetroCheckBox();
            this.metroCheckBoxProtectUAC = new MetroFramework.Controls.MetroCheckBox();
            this.metroCheckBoxProtectUSB = new MetroFramework.Controls.MetroCheckBox();
            this.metroCheckBoxProtectDownloaders = new MetroFramework.Controls.MetroCheckBox();
            this.metroTabPageStartup = new MetroFramework.Controls.MetroTabPage();
            this.dataGridViewStartup = new System.Windows.Forms.DataGridView();
            this.ColumnName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnArgs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroTabPageIncidents = new MetroFramework.Controls.MetroTabPage();
            this.dataGridViewIncidents = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumnType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumnTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumnFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroTabPageProcesses = new MetroFramework.Controls.MetroTabPage();
            this.dataGridViewProcesses = new System.Windows.Forms.DataGridView();
            this.ColumnProcessId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnProcessName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnProcessExe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnProcessArgs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnProcessMem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.metroTabPageUpdate = new MetroFramework.Controls.MetroTabPage();
            this.metroPanelUpdateSpinner = new MetroFramework.Controls.MetroPanel();
            this.metroProgressBarUpdate = new MetroFramework.Controls.MetroProgressBar();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.metroButtonUpdate = new MetroFramework.Controls.MetroButton();
            this.metroLabelUpdateNetworkThreads = new MetroFramework.Controls.MetroLabel();
            this.metroTabControlMain.SuspendLayout();
            this.metroTabPageMain.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.flowLayoutPanelProtections.SuspendLayout();
            this.metroTabPageStartup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStartup)).BeginInit();
            this.metroTabPageIncidents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncidents)).BeginInit();
            this.metroTabPageProcesses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProcesses)).BeginInit();
            this.metroTabPageUpdate.SuspendLayout();
            this.metroPanelUpdateSpinner.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // metroTabControlMain
            // 
            this.metroTabControlMain.Controls.Add(this.metroTabPageMain);
            this.metroTabControlMain.Controls.Add(this.metroTabPageStartup);
            this.metroTabControlMain.Controls.Add(this.metroTabPageIncidents);
            this.metroTabControlMain.Controls.Add(this.metroTabPageProcesses);
            this.metroTabControlMain.Controls.Add(this.metroTabPageUpdate);
            this.metroTabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroTabControlMain.HotTrack = true;
            this.metroTabControlMain.Location = new System.Drawing.Point(20, 60);
            this.metroTabControlMain.Name = "metroTabControlMain";
            this.metroTabControlMain.SelectedIndex = 2;
            this.metroTabControlMain.Size = new System.Drawing.Size(881, 472);
            this.metroTabControlMain.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroTabControlMain.TabIndex = 0;
            // 
            // metroTabPageMain
            // 
            this.metroTabPageMain.Controls.Add(this.metroButtonSaveConfig);
            this.metroTabPageMain.Controls.Add(this.flowLayoutPanel1);
            this.metroTabPageMain.Controls.Add(this.flowLayoutPanelProtections);
            this.metroTabPageMain.HorizontalScrollbarBarColor = true;
            this.metroTabPageMain.Location = new System.Drawing.Point(4, 35);
            this.metroTabPageMain.Name = "metroTabPageMain";
            this.metroTabPageMain.Padding = new System.Windows.Forms.Padding(10);
            this.metroTabPageMain.Size = new System.Drawing.Size(873, 433);
            this.metroTabPageMain.TabIndex = 0;
            this.metroTabPageMain.Text = "Main";
            this.metroTabPageMain.VerticalScrollbarBarColor = true;
            // 
            // metroButtonSaveConfig
            // 
            this.metroButtonSaveConfig.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.metroButtonSaveConfig.Location = new System.Drawing.Point(401, 385);
            this.metroButtonSaveConfig.Name = "metroButtonSaveConfig";
            this.metroButtonSaveConfig.Size = new System.Drawing.Size(462, 38);
            this.metroButtonSaveConfig.TabIndex = 5;
            this.metroButtonSaveConfig.Text = "Save";
            this.metroButtonSaveConfig.Click += new System.EventHandler(this.metroButtonSaveConfig_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowLayoutPanel1.Controls.Add(this.metroLabelFeatures);
            this.flowLayoutPanel1.Controls.Add(this.metroCheckBoxScarecrow);
            this.flowLayoutPanel1.Controls.Add(this.metroCheckBoxActivityCleaner);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(230, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(20);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(171, 413);
            this.flowLayoutPanel1.TabIndex = 4;
            // 
            // metroLabelFeatures
            // 
            this.metroLabelFeatures.AutoSize = true;
            this.metroLabelFeatures.Location = new System.Drawing.Point(20, 20);
            this.metroLabelFeatures.Margin = new System.Windows.Forms.Padding(0);
            this.metroLabelFeatures.Name = "metroLabelFeatures";
            this.metroLabelFeatures.Size = new System.Drawing.Size(58, 19);
            this.metroLabelFeatures.TabIndex = 4;
            this.metroLabelFeatures.Text = "Features";
            this.metroLabelFeatures.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // metroCheckBoxScarecrow
            // 
            this.metroCheckBoxScarecrow.AutoSize = true;
            this.metroCheckBoxScarecrow.Checked = true;
            this.metroCheckBoxScarecrow.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxScarecrow.Location = new System.Drawing.Point(23, 42);
            this.metroCheckBoxScarecrow.Name = "metroCheckBoxScarecrow";
            this.metroCheckBoxScarecrow.Size = new System.Drawing.Size(77, 15);
            this.metroCheckBoxScarecrow.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxScarecrow.TabIndex = 2;
            this.metroCheckBoxScarecrow.Text = "Scarecrow";
            this.metroCheckBoxScarecrow.UseVisualStyleBackColor = true;
            // 
            // metroCheckBoxActivityCleaner
            // 
            this.metroCheckBoxActivityCleaner.AutoSize = true;
            this.metroCheckBoxActivityCleaner.Checked = true;
            this.metroCheckBoxActivityCleaner.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxActivityCleaner.Location = new System.Drawing.Point(23, 63);
            this.metroCheckBoxActivityCleaner.Name = "metroCheckBoxActivityCleaner";
            this.metroCheckBoxActivityCleaner.Size = new System.Drawing.Size(106, 15);
            this.metroCheckBoxActivityCleaner.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxActivityCleaner.TabIndex = 5;
            this.metroCheckBoxActivityCleaner.Text = "Activity Cleaner";
            this.metroCheckBoxActivityCleaner.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanelProtections
            // 
            this.flowLayoutPanelProtections.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowLayoutPanelProtections.Controls.Add(this.metroLabelProtection);
            this.flowLayoutPanelProtections.Controls.Add(this.metroCheckBoxProtectStealers);
            this.flowLayoutPanelProtections.Controls.Add(this.metroCheckBoxProtectModifications);
            this.flowLayoutPanelProtections.Controls.Add(this.metroCheckBoxProtectUAC);
            this.flowLayoutPanelProtections.Controls.Add(this.metroCheckBoxProtectUSB);
            this.flowLayoutPanelProtections.Controls.Add(this.metroCheckBoxProtectDownloaders);
            this.flowLayoutPanelProtections.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanelProtections.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanelProtections.Name = "flowLayoutPanelProtections";
            this.flowLayoutPanelProtections.Padding = new System.Windows.Forms.Padding(20);
            this.flowLayoutPanelProtections.Size = new System.Drawing.Size(220, 413);
            this.flowLayoutPanelProtections.TabIndex = 3;
            // 
            // metroLabelProtection
            // 
            this.metroLabelProtection.AutoSize = true;
            this.metroLabelProtection.Location = new System.Drawing.Point(20, 20);
            this.metroLabelProtection.Margin = new System.Windows.Forms.Padding(0);
            this.metroLabelProtection.Name = "metroLabelProtection";
            this.metroLabelProtection.Size = new System.Drawing.Size(118, 19);
            this.metroLabelProtection.TabIndex = 4;
            this.metroLabelProtection.Text = "Protection Settings";
            this.metroLabelProtection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // metroCheckBoxProtectStealers
            // 
            this.metroCheckBoxProtectStealers.AutoSize = true;
            this.metroCheckBoxProtectStealers.Checked = true;
            this.metroCheckBoxProtectStealers.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxProtectStealers.Location = new System.Drawing.Point(23, 42);
            this.metroCheckBoxProtectStealers.Name = "metroCheckBoxProtectStealers";
            this.metroCheckBoxProtectStealers.Size = new System.Drawing.Size(132, 15);
            this.metroCheckBoxProtectStealers.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxProtectStealers.TabIndex = 2;
            this.metroCheckBoxProtectStealers.Text = "DataTheft protection";
            this.metroCheckBoxProtectStealers.UseVisualStyleBackColor = true;
            // 
            // metroCheckBoxProtectModifications
            // 
            this.metroCheckBoxProtectModifications.AutoSize = true;
            this.metroCheckBoxProtectModifications.Checked = true;
            this.metroCheckBoxProtectModifications.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxProtectModifications.Location = new System.Drawing.Point(23, 63);
            this.metroCheckBoxProtectModifications.Name = "metroCheckBoxProtectModifications";
            this.metroCheckBoxProtectModifications.Size = new System.Drawing.Size(195, 15);
            this.metroCheckBoxProtectModifications.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxProtectModifications.TabIndex = 3;
            this.metroCheckBoxProtectModifications.Text = "System modifications protection";
            this.metroCheckBoxProtectModifications.UseVisualStyleBackColor = true;
            // 
            // metroCheckBoxProtectUAC
            // 
            this.metroCheckBoxProtectUAC.AutoSize = true;
            this.metroCheckBoxProtectUAC.Checked = true;
            this.metroCheckBoxProtectUAC.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxProtectUAC.Location = new System.Drawing.Point(23, 84);
            this.metroCheckBoxProtectUAC.Name = "metroCheckBoxProtectUAC";
            this.metroCheckBoxProtectUAC.Size = new System.Drawing.Size(144, 15);
            this.metroCheckBoxProtectUAC.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxProtectUAC.TabIndex = 4;
            this.metroCheckBoxProtectUAC.Text = "UAC Bypass protection";
            this.metroCheckBoxProtectUAC.UseVisualStyleBackColor = true;
            // 
            // metroCheckBoxProtectUSB
            // 
            this.metroCheckBoxProtectUSB.AutoSize = true;
            this.metroCheckBoxProtectUSB.Checked = true;
            this.metroCheckBoxProtectUSB.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxProtectUSB.Location = new System.Drawing.Point(23, 105);
            this.metroCheckBoxProtectUSB.Name = "metroCheckBoxProtectUSB";
            this.metroCheckBoxProtectUSB.Size = new System.Drawing.Size(122, 15);
            this.metroCheckBoxProtectUSB.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxProtectUSB.TabIndex = 5;
            this.metroCheckBoxProtectUSB.Text = "BadUSB protection";
            this.metroCheckBoxProtectUSB.UseVisualStyleBackColor = true;
            // 
            // metroCheckBoxProtectDownloaders
            // 
            this.metroCheckBoxProtectDownloaders.AutoSize = true;
            this.metroCheckBoxProtectDownloaders.Checked = true;
            this.metroCheckBoxProtectDownloaders.CheckState = System.Windows.Forms.CheckState.Checked;
            this.metroCheckBoxProtectDownloaders.Location = new System.Drawing.Point(23, 126);
            this.metroCheckBoxProtectDownloaders.Name = "metroCheckBoxProtectDownloaders";
            this.metroCheckBoxProtectDownloaders.Size = new System.Drawing.Size(150, 15);
            this.metroCheckBoxProtectDownloaders.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroCheckBoxProtectDownloaders.TabIndex = 6;
            this.metroCheckBoxProtectDownloaders.Text = "Downloaders protection";
            this.metroCheckBoxProtectDownloaders.UseVisualStyleBackColor = true;
            // 
            // metroTabPageStartup
            // 
            this.metroTabPageStartup.Controls.Add(this.dataGridViewStartup);
            this.metroTabPageStartup.HorizontalScrollbarBarColor = true;
            this.metroTabPageStartup.Location = new System.Drawing.Point(4, 35);
            this.metroTabPageStartup.Name = "metroTabPageStartup";
            this.metroTabPageStartup.Padding = new System.Windows.Forms.Padding(10);
            this.metroTabPageStartup.Size = new System.Drawing.Size(873, 433);
            this.metroTabPageStartup.TabIndex = 2;
            this.metroTabPageStartup.Text = "Startup";
            this.metroTabPageStartup.VerticalScrollbarBarColor = true;
            // 
            // dataGridViewStartup
            // 
            this.dataGridViewStartup.AllowUserToAddRows = false;
            this.dataGridViewStartup.AllowUserToDeleteRows = false;
            this.dataGridViewStartup.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewStartup.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridViewStartup.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewStartup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewStartup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnName,
            this.ColumnType,
            this.ColumnPath,
            this.ColumnArgs,
            this.ColumnDescription});
            this.dataGridViewStartup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewStartup.GridColor = System.Drawing.SystemColors.InactiveCaption;
            this.dataGridViewStartup.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewStartup.Name = "dataGridViewStartup";
            this.dataGridViewStartup.ReadOnly = true;
            this.dataGridViewStartup.Size = new System.Drawing.Size(853, 413);
            this.dataGridViewStartup.TabIndex = 2;
            // 
            // ColumnName
            // 
            this.ColumnName.FillWeight = 111.4201F;
            this.ColumnName.HeaderText = "Name";
            this.ColumnName.Name = "ColumnName";
            this.ColumnName.ReadOnly = true;
            // 
            // ColumnType
            // 
            this.ColumnType.FillWeight = 91.37055F;
            this.ColumnType.HeaderText = "Type";
            this.ColumnType.Name = "ColumnType";
            this.ColumnType.ReadOnly = true;
            // 
            // ColumnPath
            // 
            this.ColumnPath.FillWeight = 111.4201F;
            this.ColumnPath.HeaderText = "Path";
            this.ColumnPath.Name = "ColumnPath";
            this.ColumnPath.ReadOnly = true;
            // 
            // ColumnArgs
            // 
            this.ColumnArgs.FillWeight = 111.4201F;
            this.ColumnArgs.HeaderText = "Args";
            this.ColumnArgs.Name = "ColumnArgs";
            this.ColumnArgs.ReadOnly = true;
            // 
            // ColumnDescription
            // 
            this.ColumnDescription.FillWeight = 111.4201F;
            this.ColumnDescription.HeaderText = "Description";
            this.ColumnDescription.Name = "ColumnDescription";
            this.ColumnDescription.ReadOnly = true;
            // 
            // metroTabPageIncidents
            // 
            this.metroTabPageIncidents.Controls.Add(this.dataGridViewIncidents);
            this.metroTabPageIncidents.HorizontalScrollbarBarColor = true;
            this.metroTabPageIncidents.Location = new System.Drawing.Point(4, 35);
            this.metroTabPageIncidents.Name = "metroTabPageIncidents";
            this.metroTabPageIncidents.Padding = new System.Windows.Forms.Padding(10);
            this.metroTabPageIncidents.Size = new System.Drawing.Size(873, 433);
            this.metroTabPageIncidents.TabIndex = 1;
            this.metroTabPageIncidents.Text = "Incidents";
            this.metroTabPageIncidents.VerticalScrollbarBarColor = true;
            // 
            // dataGridViewIncidents
            // 
            this.dataGridViewIncidents.AllowUserToAddRows = false;
            this.dataGridViewIncidents.AllowUserToDeleteRows = false;
            this.dataGridViewIncidents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewIncidents.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridViewIncidents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewIncidents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIncidents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumnType,
            this.ColumnProcess,
            this.dataGridViewTextBoxColumnTime,
            this.dataGridViewTextBoxColumnFile});
            this.dataGridViewIncidents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewIncidents.GridColor = System.Drawing.SystemColors.InactiveCaption;
            this.dataGridViewIncidents.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewIncidents.Name = "dataGridViewIncidents";
            this.dataGridViewIncidents.ReadOnly = true;
            this.dataGridViewIncidents.Size = new System.Drawing.Size(853, 413);
            this.dataGridViewIncidents.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumnType
            // 
            this.dataGridViewTextBoxColumnType.FillWeight = 91.37055F;
            this.dataGridViewTextBoxColumnType.HeaderText = "Type";
            this.dataGridViewTextBoxColumnType.Name = "dataGridViewTextBoxColumnType";
            this.dataGridViewTextBoxColumnType.ReadOnly = true;
            // 
            // ColumnProcess
            // 
            this.ColumnProcess.HeaderText = "Process";
            this.ColumnProcess.Name = "ColumnProcess";
            this.ColumnProcess.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumnTime
            // 
            this.dataGridViewTextBoxColumnTime.FillWeight = 111.4201F;
            this.dataGridViewTextBoxColumnTime.HeaderText = "Time";
            this.dataGridViewTextBoxColumnTime.Name = "dataGridViewTextBoxColumnTime";
            this.dataGridViewTextBoxColumnTime.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumnFile
            // 
            this.dataGridViewTextBoxColumnFile.FillWeight = 111.4201F;
            this.dataGridViewTextBoxColumnFile.HeaderText = "File";
            this.dataGridViewTextBoxColumnFile.Name = "dataGridViewTextBoxColumnFile";
            this.dataGridViewTextBoxColumnFile.ReadOnly = true;
            // 
            // metroTabPageProcesses
            // 
            this.metroTabPageProcesses.Controls.Add(this.dataGridViewProcesses);
            this.metroTabPageProcesses.HorizontalScrollbarBarColor = true;
            this.metroTabPageProcesses.Location = new System.Drawing.Point(4, 35);
            this.metroTabPageProcesses.Name = "metroTabPageProcesses";
            this.metroTabPageProcesses.Padding = new System.Windows.Forms.Padding(10);
            this.metroTabPageProcesses.Size = new System.Drawing.Size(873, 433);
            this.metroTabPageProcesses.TabIndex = 3;
            this.metroTabPageProcesses.Text = "Processes";
            this.metroTabPageProcesses.VerticalScrollbarBarColor = true;
            // 
            // dataGridViewProcesses
            // 
            this.dataGridViewProcesses.AllowUserToAddRows = false;
            this.dataGridViewProcesses.AllowUserToDeleteRows = false;
            this.dataGridViewProcesses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProcesses.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridViewProcesses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewProcesses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProcesses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnProcessId,
            this.ColumnProcessName,
            this.ColumnProcessExe,
            this.ColumnProcessArgs,
            this.ColumnProcessMem});
            this.dataGridViewProcesses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewProcesses.GridColor = System.Drawing.SystemColors.InactiveCaption;
            this.dataGridViewProcesses.Location = new System.Drawing.Point(10, 10);
            this.dataGridViewProcesses.Name = "dataGridViewProcesses";
            this.dataGridViewProcesses.ReadOnly = true;
            this.dataGridViewProcesses.Size = new System.Drawing.Size(853, 413);
            this.dataGridViewProcesses.TabIndex = 4;
            // 
            // ColumnProcessId
            // 
            this.ColumnProcessId.HeaderText = "PID";
            this.ColumnProcessId.Name = "ColumnProcessId";
            this.ColumnProcessId.ReadOnly = true;
            // 
            // ColumnProcessName
            // 
            this.ColumnProcessName.HeaderText = "Name";
            this.ColumnProcessName.Name = "ColumnProcessName";
            this.ColumnProcessName.ReadOnly = true;
            // 
            // ColumnProcessExe
            // 
            this.ColumnProcessExe.HeaderText = "File";
            this.ColumnProcessExe.Name = "ColumnProcessExe";
            this.ColumnProcessExe.ReadOnly = true;
            // 
            // ColumnProcessArgs
            // 
            this.ColumnProcessArgs.HeaderText = "Args";
            this.ColumnProcessArgs.Name = "ColumnProcessArgs";
            this.ColumnProcessArgs.ReadOnly = true;
            // 
            // ColumnProcessMem
            // 
            this.ColumnProcessMem.HeaderText = "Memory";
            this.ColumnProcessMem.Name = "ColumnProcessMem";
            this.ColumnProcessMem.ReadOnly = true;
            // 
            // metroTabPageUpdate
            // 
            this.metroTabPageUpdate.Controls.Add(this.metroPanelUpdateSpinner);
            this.metroTabPageUpdate.Controls.Add(this.metroPanel1);
            this.metroTabPageUpdate.HorizontalScrollbarBarColor = true;
            this.metroTabPageUpdate.Location = new System.Drawing.Point(4, 35);
            this.metroTabPageUpdate.Name = "metroTabPageUpdate";
            this.metroTabPageUpdate.Size = new System.Drawing.Size(873, 433);
            this.metroTabPageUpdate.TabIndex = 4;
            this.metroTabPageUpdate.Text = "Update";
            this.metroTabPageUpdate.VerticalScrollbarBarColor = true;
            // 
            // metroPanelUpdateSpinner
            // 
            this.metroPanelUpdateSpinner.Controls.Add(this.metroProgressBarUpdate);
            this.metroPanelUpdateSpinner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanelUpdateSpinner.HorizontalScrollbarBarColor = true;
            this.metroPanelUpdateSpinner.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanelUpdateSpinner.HorizontalScrollbarSize = 10;
            this.metroPanelUpdateSpinner.Location = new System.Drawing.Point(353, 0);
            this.metroPanelUpdateSpinner.Name = "metroPanelUpdateSpinner";
            this.metroPanelUpdateSpinner.Padding = new System.Windows.Forms.Padding(10);
            this.metroPanelUpdateSpinner.Size = new System.Drawing.Size(520, 433);
            this.metroPanelUpdateSpinner.TabIndex = 7;
            this.metroPanelUpdateSpinner.VerticalScrollbarBarColor = true;
            this.metroPanelUpdateSpinner.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanelUpdateSpinner.VerticalScrollbarSize = 10;
            // 
            // metroProgressBarUpdate
            // 
            this.metroProgressBarUpdate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.metroProgressBarUpdate.Location = new System.Drawing.Point(10, 381);
            this.metroProgressBarUpdate.Name = "metroProgressBarUpdate";
            this.metroProgressBarUpdate.Size = new System.Drawing.Size(500, 42);
            this.metroProgressBarUpdate.Style = MetroFramework.MetroColorStyle.Teal;
            this.metroProgressBarUpdate.TabIndex = 2;
            // 
            // metroPanel1
            // 
            this.metroPanel1.Controls.Add(this.metroButtonUpdate);
            this.metroPanel1.Controls.Add(this.metroLabelUpdateNetworkThreads);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(0, 0);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.metroPanel1.Size = new System.Drawing.Size(353, 433);
            this.metroPanel1.TabIndex = 5;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // metroButtonUpdate
            // 
            this.metroButtonUpdate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.metroButtonUpdate.Location = new System.Drawing.Point(10, 381);
            this.metroButtonUpdate.Name = "metroButtonUpdate";
            this.metroButtonUpdate.Size = new System.Drawing.Size(333, 42);
            this.metroButtonUpdate.TabIndex = 6;
            this.metroButtonUpdate.Text = "Update all";
            this.metroButtonUpdate.Click += new System.EventHandler(this.metroButtonUpdate_Click);
            // 
            // metroLabelUpdateNetworkThreads
            // 
            this.metroLabelUpdateNetworkThreads.AutoSize = true;
            this.metroLabelUpdateNetworkThreads.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroLabelUpdateNetworkThreads.Location = new System.Drawing.Point(10, 10);
            this.metroLabelUpdateNetworkThreads.Name = "metroLabelUpdateNetworkThreads";
            this.metroLabelUpdateNetworkThreads.Size = new System.Drawing.Size(234, 19);
            this.metroLabelUpdateNetworkThreads.TabIndex = 5;
            this.metroLabelUpdateNetworkThreads.Text = "Network threats updated at 17.0.1.2025";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = MetroFramework.Drawing.MetroBorderStyle.FixedSingle;
            this.ClientSize = new System.Drawing.Size(921, 552);
            this.Controls.Add(this.metroTabControlMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Style = MetroFramework.MetroColorStyle.Teal;
            this.Text = "LightBorn";
            this.metroTabControlMain.ResumeLayout(false);
            this.metroTabPageMain.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.flowLayoutPanelProtections.ResumeLayout(false);
            this.flowLayoutPanelProtections.PerformLayout();
            this.metroTabPageStartup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStartup)).EndInit();
            this.metroTabPageIncidents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncidents)).EndInit();
            this.metroTabPageProcesses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProcesses)).EndInit();
            this.metroTabPageUpdate.ResumeLayout(false);
            this.metroPanelUpdateSpinner.ResumeLayout(false);
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroTabControl metroTabControlMain;
        private MetroFramework.Controls.MetroTabPage metroTabPageMain;
        private MetroFramework.Controls.MetroTabPage metroTabPageIncidents;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProtections;
        private MetroFramework.Controls.MetroLabel metroLabelProtection;
        private MetroFramework.Controls.MetroTabPage metroTabPageStartup;
        private System.Windows.Forms.DataGridView dataGridViewStartup;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumnType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumnTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumnFile;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private MetroFramework.Controls.MetroLabel metroLabelFeatures;
        private MetroFramework.Controls.MetroTabPage metroTabPageProcesses;
        private System.Windows.Forms.DataGridView dataGridViewProcesses;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnArgs;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcessId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcessName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcessExe;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcessArgs;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnProcessMem;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxProtectStealers;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxProtectModifications;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxProtectUAC;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxProtectUSB;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxScarecrow;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxActivityCleaner;
        private MetroFramework.Controls.MetroButton metroButtonSaveConfig;
        private MetroFramework.Controls.MetroTabPage metroTabPageUpdate;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroButton metroButtonUpdate;
        private MetroFramework.Controls.MetroLabel metroLabelUpdateNetworkThreads;
        private MetroFramework.Controls.MetroPanel metroPanelUpdateSpinner;
        private MetroFramework.Controls.MetroProgressBar metroProgressBarUpdate;
        public MetroFramework.Controls.MetroCheckBox metroCheckBoxProtectDownloaders;
        public System.Windows.Forms.DataGridView dataGridViewIncidents;
    }
}

