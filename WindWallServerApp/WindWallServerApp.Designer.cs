namespace WindWallServerApp
{
    partial class WindWallServerApp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WindWallServerApp));
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.lbClients = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.tcLog = new System.Windows.Forms.TabControl();
            this.tpClientLog = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dgvClient = new System.Windows.Forms.DataGridView();
            this.dgvHac = new System.Windows.Forms.DataGridView();
            this.lbHacs = new System.Windows.Forms.ListBox();
            this.cbExpandMessages = new System.Windows.Forms.CheckBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miTestCert = new System.Windows.Forms.ToolStripMenuItem();
            this.miTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.cbShowInfo = new System.Windows.Forms.CheckBox();
            this.cbShowSync = new System.Windows.Forms.CheckBox();
            this.btnImitate = new System.Windows.Forms.Button();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDatetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDirection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tcLog.SuspendLayout();
            this.tpClientLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHac)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(3, 3);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(95, 23);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.Start_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(104, 3);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(95, 23);
            this.btnStop.TabIndex = 4;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.Stop_Click);
            // 
            // lbClients
            // 
            this.lbClients.DisplayMember = "Remote";
            this.lbClients.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbClients.FormattingEnabled = true;
            this.lbClients.Location = new System.Drawing.Point(562, 0);
            this.lbClients.Name = "lbClients";
            this.lbClients.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lbClients.Size = new System.Drawing.Size(140, 764);
            this.lbClients.TabIndex = 5;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(205, 3);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(95, 23);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear Log";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // tcLog
            // 
            this.tcLog.Controls.Add(this.tpClientLog);
            this.tcLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcLog.Location = new System.Drawing.Point(0, 53);
            this.tcLog.Name = "tcLog";
            this.tcLog.SelectedIndex = 0;
            this.tcLog.Size = new System.Drawing.Size(1389, 796);
            this.tcLog.TabIndex = 16;
            // 
            // tpClientLog
            // 
            this.tpClientLog.Controls.Add(this.splitContainer1);
            this.tpClientLog.Location = new System.Drawing.Point(4, 22);
            this.tpClientLog.Name = "tpClientLog";
            this.tpClientLog.Padding = new System.Windows.Forms.Padding(3);
            this.tpClientLog.Size = new System.Drawing.Size(1381, 770);
            this.tpClientLog.TabIndex = 0;
            this.tpClientLog.Text = "Client Log";
            this.tpClientLog.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvClient);
            this.splitContainer1.Panel1.Controls.Add(this.lbClients);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvHac);
            this.splitContainer1.Panel2.Controls.Add(this.lbHacs);
            this.splitContainer1.Size = new System.Drawing.Size(1375, 764);
            this.splitContainer1.SplitterDistance = 702;
            this.splitContainer1.TabIndex = 2;
            // 
            // dgvClient
            // 
            this.dgvClient.AllowUserToAddRows = false;
            this.dgvClient.AllowUserToDeleteRows = false;
            this.dgvClient.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgvClient.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvClient.ColumnHeadersVisible = false;
            this.dgvClient.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.colDatetime,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClient.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClient.Location = new System.Drawing.Point(0, 0);
            this.dgvClient.Name = "dgvClient";
            this.dgvClient.RowHeadersVisible = false;
            this.dgvClient.RowTemplate.Height = 10;
            this.dgvClient.Size = new System.Drawing.Size(562, 764);
            this.dgvClient.TabIndex = 8;
            this.dgvClient.Click += new System.EventHandler(this.LogClick);
            // 
            // dgvHac
            // 
            this.dgvHac.AllowUserToAddRows = false;
            this.dgvHac.AllowUserToDeleteRows = false;
            this.dgvHac.AllowUserToResizeRows = false;
            this.dgvHac.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgvHac.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvHac.ColumnHeadersVisible = false;
            this.dgvHac.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDirection,
            this.dataGridViewTextBoxColumn5,
            this.colSubject,
            this.colType,
            this.colData});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHac.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHac.Location = new System.Drawing.Point(0, 0);
            this.dgvHac.Name = "dgvHac";
            this.dgvHac.RowHeadersVisible = false;
            this.dgvHac.RowTemplate.Height = 10;
            this.dgvHac.Size = new System.Drawing.Size(529, 764);
            this.dgvHac.TabIndex = 7;
            this.dgvHac.Click += new System.EventHandler(this.LogClick);
            // 
            // lbHacs
            // 
            this.lbHacs.DisplayMember = "Remote";
            this.lbHacs.Dock = System.Windows.Forms.DockStyle.Right;
            this.lbHacs.FormattingEnabled = true;
            this.lbHacs.Location = new System.Drawing.Point(529, 0);
            this.lbHacs.Name = "lbHacs";
            this.lbHacs.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lbHacs.Size = new System.Drawing.Size(140, 764);
            this.lbHacs.TabIndex = 6;
            // 
            // cbExpandMessages
            // 
            this.cbExpandMessages.AutoSize = true;
            this.cbExpandMessages.Checked = true;
            this.cbExpandMessages.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbExpandMessages.Location = new System.Drawing.Point(387, 7);
            this.cbExpandMessages.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.cbExpandMessages.Name = "cbExpandMessages";
            this.cbExpandMessages.Size = new System.Drawing.Size(112, 17);
            this.cbExpandMessages.TabIndex = 18;
            this.cbExpandMessages.Text = "Expand messages";
            this.cbExpandMessages.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1389, 24);
            this.menuStrip1.TabIndex = 20;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miTestCert,
            this.miTest,
            this.toolStripSeparator1,
            this.miExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // miTestCert
            // 
            this.miTestCert.Name = "miTestCert";
            this.miTestCert.Size = new System.Drawing.Size(158, 22);
            this.miTestCert.Text = "Test certificate";
            this.miTestCert.Click += new System.EventHandler(this.TestCert_Click);
            // 
            // miTest
            // 
            this.miTest.Enabled = false;
            this.miTest.Name = "miTest";
            this.miTest.Size = new System.Drawing.Size(158, 22);
            this.miTest.Text = "Test connection";
            this.miTest.Click += new System.EventHandler(this.Test_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(155, 6);
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(158, 22);
            this.miExit.Text = "Exit";
            this.miExit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // cbShowInfo
            // 
            this.cbShowInfo.AutoSize = true;
            this.cbShowInfo.Location = new System.Drawing.Point(505, 7);
            this.cbShowInfo.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.cbShowInfo.Name = "cbShowInfo";
            this.cbShowInfo.Size = new System.Drawing.Size(73, 17);
            this.cbShowInfo.TabIndex = 54;
            this.cbShowInfo.Text = "Show info";
            this.cbShowInfo.UseVisualStyleBackColor = true;
            // 
            // cbShowSync
            // 
            this.cbShowSync.AutoSize = true;
            this.cbShowSync.Location = new System.Drawing.Point(584, 7);
            this.cbShowSync.Margin = new System.Windows.Forms.Padding(3, 7, 3, 3);
            this.cbShowSync.Name = "cbShowSync";
            this.cbShowSync.Size = new System.Drawing.Size(100, 17);
            this.cbShowSync.TabIndex = 55;
            this.cbShowSync.Text = "Show sync flow";
            this.cbShowSync.UseVisualStyleBackColor = true;
            // 
            // btnImitate
            // 
            this.btnImitate.Location = new System.Drawing.Point(306, 3);
            this.btnImitate.Name = "btnImitate";
            this.btnImitate.Size = new System.Drawing.Size(75, 23);
            this.btnImitate.TabIndex = 56;
            this.btnImitate.Text = "Drop Hac";
            this.btnImitate.UseVisualStyleBackColor = true;
            this.btnImitate.Click += new System.EventHandler(this.DropHac_Click);
            // 
            // flpButtons
            // 
            this.flpButtons.AutoSize = true;
            this.flpButtons.Controls.Add(this.btnStart);
            this.flpButtons.Controls.Add(this.btnStop);
            this.flpButtons.Controls.Add(this.btnClear);
            this.flpButtons.Controls.Add(this.btnImitate);
            this.flpButtons.Controls.Add(this.cbExpandMessages);
            this.flpButtons.Controls.Add(this.cbShowInfo);
            this.flpButtons.Controls.Add(this.cbShowSync);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpButtons.Location = new System.Drawing.Point(0, 24);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Size = new System.Drawing.Size(1389, 29);
            this.flpButtons.TabIndex = 57;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "dicrection";
            this.dataGridViewTextBoxColumn1.HeaderText = "Dicrection";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 5;
            // 
            // colDatetime
            // 
            this.colDatetime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDatetime.DataPropertyName = "datetime";
            this.colDatetime.HeaderText = "DateTime";
            this.colDatetime.Name = "colDatetime";
            this.colDatetime.ReadOnly = true;
            this.colDatetime.Width = 5;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "subject";
            this.dataGridViewTextBoxColumn2.HeaderText = "Subject";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 5;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "type";
            this.dataGridViewTextBoxColumn3.HeaderText = "Type";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 5;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "data";
            this.dataGridViewTextBoxColumn4.HeaderText = "Data";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 400;
            // 
            // colDirection
            // 
            this.colDirection.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDirection.DataPropertyName = "dicrection";
            this.colDirection.HeaderText = "Dicrection";
            this.colDirection.Name = "colDirection";
            this.colDirection.ReadOnly = true;
            this.colDirection.Width = 5;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "datetime";
            this.dataGridViewTextBoxColumn5.HeaderText = "DateTime";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 5;
            // 
            // colSubject
            // 
            this.colSubject.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSubject.DataPropertyName = "subject";
            this.colSubject.HeaderText = "Subject";
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            this.colSubject.Width = 5;
            // 
            // colType
            // 
            this.colType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colType.DataPropertyName = "type";
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Width = 5;
            // 
            // colData
            // 
            this.colData.DataPropertyName = "data";
            this.colData.HeaderText = "Data";
            this.colData.Name = "colData";
            this.colData.ReadOnly = true;
            this.colData.Width = 400;
            // 
            // WindWallServerApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1389, 849);
            this.Controls.Add(this.tcLog);
            this.Controls.Add(this.flpButtons);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(730, 500);
            this.Name = "WindWallServerApp";
            this.Text = "WindWall Server Application";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ServerForm_FormClosing);
            this.tcLog.ResumeLayout(false);
            this.tpClientLog.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClient)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHac)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.flpButtons.ResumeLayout(false);
            this.flpButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.ListBox lbClients;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TabControl tcLog;
        private System.Windows.Forms.TabPage tpClientLog;
        private System.Windows.Forms.CheckBox cbExpandMessages;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.CheckBox cbShowInfo;
        private System.Windows.Forms.CheckBox cbShowSync;
        private System.Windows.Forms.Button btnImitate;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox lbHacs;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.ToolStripMenuItem miTest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem miTestCert;
        private System.Windows.Forms.DataGridView dgvHac;
        private System.Windows.Forms.DataGridView dgvClient;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDirection;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;
    }
}

