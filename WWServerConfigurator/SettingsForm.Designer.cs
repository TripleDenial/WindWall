namespace WWServerConfigurator
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tpServerSettings = new System.Windows.Forms.TabPage();
            this.gbServiceWw = new System.Windows.Forms.GroupBox();
            this.btnWwLog = new System.Windows.Forms.Button();
            this.btnWwStop = new System.Windows.Forms.Button();
            this.btnWwRestart = new System.Windows.Forms.Button();
            this.btnWwStart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lServiceWw = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbInstallFolder = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnTest = new System.Windows.Forms.Button();
            this.cbCert = new System.Windows.Forms.ComboBox();
            this.cbLocation = new System.Windows.Forms.ComboBox();
            this.cbStore = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbConnectionTimeout = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.tbControllerPort = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tbClientPort = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tbCheckPeriod = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tbCatalog = new System.Windows.Forms.TextBox();
            this.tbServer = new System.Windows.Forms.TextBox();
            this.tbPassword = new System.Windows.Forms.TextBox();
            this.tbUserid = new System.Windows.Forms.TextBox();
            this.tpControllersClients = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lvClients = new System.Windows.Forms.ListView();
            this.colIp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colLogin = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lvHacs = new System.Windows.Forms.ListView();
            this.colAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpLog = new System.Windows.Forms.TabPage();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.colDirection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDatetime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.tpAbout = new System.Windows.Forms.TabPage();
            this.lVersion = new System.Windows.Forms.Label();
            this.lProgramName = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.cbLogLevel = new System.Windows.Forms.ComboBox();
            this.lLogLevel = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tpServerSettings.SuspendLayout();
            this.gbServiceWw.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tpControllersClients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tpLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.tpAbout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tpServerSettings);
            this.tabControl1.Controls.Add(this.tpControllersClients);
            this.tabControl1.Controls.Add(this.tpLog);
            this.tabControl1.Controls.Add(this.tpAbout);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(459, 518);
            this.tabControl1.TabIndex = 0;
            // 
            // tpServerSettings
            // 
            this.tpServerSettings.Controls.Add(this.gbServiceWw);
            this.tpServerSettings.Controls.Add(this.groupBox4);
            this.tpServerSettings.Controls.Add(this.btnRefresh);
            this.tpServerSettings.Controls.Add(this.btnApply);
            this.tpServerSettings.Controls.Add(this.groupBox3);
            this.tpServerSettings.Controls.Add(this.groupBox2);
            this.tpServerSettings.Controls.Add(this.groupBox1);
            this.tpServerSettings.Location = new System.Drawing.Point(4, 22);
            this.tpServerSettings.Name = "tpServerSettings";
            this.tpServerSettings.Size = new System.Drawing.Size(451, 492);
            this.tpServerSettings.TabIndex = 2;
            this.tpServerSettings.Text = "Настройки сервера";
            this.tpServerSettings.UseVisualStyleBackColor = true;
            // 
            // gbServiceWw
            // 
            this.gbServiceWw.Controls.Add(this.lLogLevel);
            this.gbServiceWw.Controls.Add(this.cbLogLevel);
            this.gbServiceWw.Controls.Add(this.btnWwLog);
            this.gbServiceWw.Controls.Add(this.btnWwStop);
            this.gbServiceWw.Controls.Add(this.btnWwRestart);
            this.gbServiceWw.Controls.Add(this.btnWwStart);
            this.gbServiceWw.Controls.Add(this.label1);
            this.gbServiceWw.Controls.Add(this.lServiceWw);
            this.gbServiceWw.Location = new System.Drawing.Point(8, 6);
            this.gbServiceWw.Name = "gbServiceWw";
            this.gbServiceWw.Size = new System.Drawing.Size(434, 81);
            this.gbServiceWw.TabIndex = 13;
            this.gbServiceWw.TabStop = false;
            this.gbServiceWw.Text = "Служба сервера Аспект СКД";
            // 
            // btnWwLog
            // 
            this.btnWwLog.Location = new System.Drawing.Point(327, 49);
            this.btnWwLog.Name = "btnWwLog";
            this.btnWwLog.Size = new System.Drawing.Size(97, 23);
            this.btnWwLog.TabIndex = 6;
            this.btnWwLog.Text = "Лог-файл";
            this.btnWwLog.UseVisualStyleBackColor = true;
            this.btnWwLog.Click += new System.EventHandler(this.WwLog_Click);
            // 
            // btnWwStop
            // 
            this.btnWwStop.Enabled = false;
            this.btnWwStop.Location = new System.Drawing.Point(220, 49);
            this.btnWwStop.Name = "btnWwStop";
            this.btnWwStop.Size = new System.Drawing.Size(101, 23);
            this.btnWwStop.TabIndex = 5;
            this.btnWwStop.Text = "Остановить";
            this.btnWwStop.UseVisualStyleBackColor = true;
            this.btnWwStop.Click += new System.EventHandler(this.WwStop_Click);
            // 
            // btnWwRestart
            // 
            this.btnWwRestart.Enabled = false;
            this.btnWwRestart.Location = new System.Drawing.Point(113, 49);
            this.btnWwRestart.Name = "btnWwRestart";
            this.btnWwRestart.Size = new System.Drawing.Size(101, 23);
            this.btnWwRestart.TabIndex = 4;
            this.btnWwRestart.Text = "Перезапустить";
            this.btnWwRestart.UseVisualStyleBackColor = true;
            this.btnWwRestart.Click += new System.EventHandler(this.WwRestart_Click);
            // 
            // btnWwStart
            // 
            this.btnWwStart.Location = new System.Drawing.Point(6, 49);
            this.btnWwStart.Name = "btnWwStart";
            this.btnWwStart.Size = new System.Drawing.Size(101, 23);
            this.btnWwStart.TabIndex = 3;
            this.btnWwStart.Text = "Запустить";
            this.btnWwStart.UseVisualStyleBackColor = true;
            this.btnWwStart.Click += new System.EventHandler(this.WwStart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Состояние";
            // 
            // lServiceWw
            // 
            this.lServiceWw.AutoSize = true;
            this.lServiceWw.ForeColor = System.Drawing.Color.DarkRed;
            this.lServiceWw.Location = new System.Drawing.Point(84, 26);
            this.lServiceWw.Name = "lServiceWw";
            this.lServiceWw.Size = new System.Drawing.Size(0, 13);
            this.lServiceWw.TabIndex = 2;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tbInstallFolder);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Location = new System.Drawing.Point(8, 174);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(434, 69);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Пути к файлам";
            // 
            // tbInstallFolder
            // 
            this.tbInstallFolder.Location = new System.Drawing.Point(125, 19);
            this.tbInstallFolder.Name = "tbInstallFolder";
            this.tbInstallFolder.Size = new System.Drawing.Size(299, 20);
            this.tbInstallFolder.TabIndex = 2;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "Папка программы";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(8, 465);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 11;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(367, 465);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 10;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.Apply_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnTest);
            this.groupBox3.Controls.Add(this.cbCert);
            this.groupBox3.Controls.Add(this.cbLocation);
            this.groupBox3.Controls.Add(this.cbStore);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Location = new System.Drawing.Point(8, 93);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(434, 75);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Сертификаты";
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(355, 17);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(69, 23);
            this.btnTest.TabIndex = 7;
            this.btnTest.Text = "Тест соединения";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.Test_Click);
            // 
            // cbCert
            // 
            this.cbCert.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCert.FormattingEnabled = true;
            this.cbCert.Location = new System.Drawing.Point(9, 46);
            this.cbCert.Name = "cbCert";
            this.cbCert.Size = new System.Drawing.Size(415, 21);
            this.cbCert.TabIndex = 6;
            // 
            // cbLocation
            // 
            this.cbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLocation.FormattingEnabled = true;
            this.cbLocation.Location = new System.Drawing.Point(234, 19);
            this.cbLocation.Name = "cbLocation";
            this.cbLocation.Size = new System.Drawing.Size(115, 21);
            this.cbLocation.TabIndex = 5;
            // 
            // cbStore
            // 
            this.cbStore.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStore.FormattingEnabled = true;
            this.cbStore.Location = new System.Drawing.Point(125, 19);
            this.cbStore.Name = "cbStore";
            this.cbStore.Size = new System.Drawing.Size(103, 21);
            this.cbStore.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(113, 13);
            this.label9.TabIndex = 0;
            this.label9.Text = "Сертификат сервера";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.tbConnectionTimeout);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.tbControllerPort);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.tbClientPort);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.tbCheckPeriod);
            this.groupBox2.Location = new System.Drawing.Point(8, 331);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(434, 128);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Параметры связи";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(167, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Время простоя соединения, мс";
            // 
            // tbConnectionTimeout
            // 
            this.tbConnectionTimeout.Location = new System.Drawing.Point(221, 19);
            this.tbConnectionTimeout.Name = "tbConnectionTimeout";
            this.tbConnectionTimeout.Size = new System.Drawing.Size(100, 20);
            this.tbConnectionTimeout.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(5, 100);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(209, 13);
            this.label14.TabIndex = 9;
            this.label14.Text = "Порт прослушивания для контроллеров";
            // 
            // tbControllerPort
            // 
            this.tbControllerPort.Location = new System.Drawing.Point(221, 97);
            this.tbControllerPort.Name = "tbControllerPort";
            this.tbControllerPort.Size = new System.Drawing.Size(100, 20);
            this.tbControllerPort.TabIndex = 8;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 74);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(185, 13);
            this.label13.TabIndex = 7;
            this.label13.Text = "Порт прослушивания для клиентов";
            // 
            // tbClientPort
            // 
            this.tbClientPort.Location = new System.Drawing.Point(221, 71);
            this.tbClientPort.Name = "tbClientPort";
            this.tbClientPort.Size = new System.Drawing.Size(100, 20);
            this.tbClientPort.TabIndex = 6;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(6, 48);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(178, 13);
            this.label12.TabIndex = 5;
            this.label12.Text = "Интервал опроса соединений, мс";
            // 
            // tbCheckPeriod
            // 
            this.tbCheckPeriod.Location = new System.Drawing.Point(221, 45);
            this.tbCheckPeriod.Name = "tbCheckPeriod";
            this.tbCheckPeriod.Size = new System.Drawing.Size(100, 20);
            this.tbCheckPeriod.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.tbCatalog);
            this.groupBox1.Controls.Add(this.tbServer);
            this.groupBox1.Controls.Add(this.tbPassword);
            this.groupBox1.Controls.Add(this.tbUserid);
            this.groupBox1.Location = new System.Drawing.Point(8, 249);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(434, 76);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Подключение к БД";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 13);
            this.label8.TabIndex = 7;
            this.label8.Text = "Имя базы";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 13);
            this.label7.TabIndex = 6;
            this.label7.Text = "Сервер";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(273, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Пароль";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(273, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Логин";
            // 
            // tbCatalog
            // 
            this.tbCatalog.Location = new System.Drawing.Point(70, 45);
            this.tbCatalog.Name = "tbCatalog";
            this.tbCatalog.Size = new System.Drawing.Size(197, 20);
            this.tbCatalog.TabIndex = 3;
            // 
            // tbServer
            // 
            this.tbServer.Location = new System.Drawing.Point(70, 19);
            this.tbServer.Name = "tbServer";
            this.tbServer.Size = new System.Drawing.Size(197, 20);
            this.tbServer.TabIndex = 2;
            // 
            // tbPassword
            // 
            this.tbPassword.Location = new System.Drawing.Point(324, 45);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.PasswordChar = '*';
            this.tbPassword.Size = new System.Drawing.Size(100, 20);
            this.tbPassword.TabIndex = 1;
            // 
            // tbUserid
            // 
            this.tbUserid.Location = new System.Drawing.Point(324, 19);
            this.tbUserid.Name = "tbUserid";
            this.tbUserid.Size = new System.Drawing.Size(100, 20);
            this.tbUserid.TabIndex = 0;
            // 
            // tpControllersClients
            // 
            this.tpControllersClients.Controls.Add(this.splitContainer1);
            this.tpControllersClients.Location = new System.Drawing.Point(4, 22);
            this.tpControllersClients.Name = "tpControllersClients";
            this.tpControllersClients.Padding = new System.Windows.Forms.Padding(3);
            this.tpControllersClients.Size = new System.Drawing.Size(451, 492);
            this.tpControllersClients.TabIndex = 1;
            this.tpControllersClients.Text = "Контроллеры и клиенты";
            this.tpControllersClients.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.lvClients);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lvHacs);
            this.splitContainer1.Size = new System.Drawing.Size(445, 486);
            this.splitContainer1.SplitterDistance = 229;
            this.splitContainer1.TabIndex = 4;
            // 
            // lvClients
            // 
            this.lvClients.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIp,
            this.colLogin});
            this.lvClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvClients.FullRowSelect = true;
            this.lvClients.GridLines = true;
            this.lvClients.HideSelection = false;
            this.lvClients.Location = new System.Drawing.Point(0, 0);
            this.lvClients.Name = "lvClients";
            this.lvClients.Size = new System.Drawing.Size(229, 486);
            this.lvClients.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvClients.TabIndex = 0;
            this.lvClients.UseCompatibleStateImageBehavior = false;
            this.lvClients.View = System.Windows.Forms.View.Details;
            // 
            // colIp
            // 
            this.colIp.Text = "Адрес";
            // 
            // colLogin
            // 
            this.colLogin.Text = "Имя";
            // 
            // lvHacs
            // 
            this.lvHacs.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colAddress,
            this.colName});
            this.lvHacs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvHacs.GridLines = true;
            this.lvHacs.HideSelection = false;
            this.lvHacs.Location = new System.Drawing.Point(0, 0);
            this.lvHacs.Name = "lvHacs";
            this.lvHacs.Size = new System.Drawing.Size(212, 486);
            this.lvHacs.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lvHacs.TabIndex = 0;
            this.lvHacs.UseCompatibleStateImageBehavior = false;
            this.lvHacs.View = System.Windows.Forms.View.Details;
            // 
            // colAddress
            // 
            this.colAddress.Text = "Адрес";
            // 
            // colName
            // 
            this.colName.Text = "Название";
            // 
            // tpLog
            // 
            this.tpLog.Controls.Add(this.dgvLog);
            this.tpLog.Controls.Add(this.btnClearLog);
            this.tpLog.Location = new System.Drawing.Point(4, 22);
            this.tpLog.Name = "tpLog";
            this.tpLog.Size = new System.Drawing.Size(451, 492);
            this.tpLog.TabIndex = 3;
            this.tpLog.Text = "Журнал";
            this.tpLog.UseVisualStyleBackColor = true;
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLog.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgvLog.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLog.ColumnHeadersVisible = false;
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDirection,
            this.colDatetime,
            this.colSubject,
            this.colType,
            this.colData});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLog.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLog.Location = new System.Drawing.Point(3, 3);
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.RowTemplate.Height = 10;
            this.dgvLog.Size = new System.Drawing.Size(445, 457);
            this.dgvLog.TabIndex = 8;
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
            // colDatetime
            // 
            this.colDatetime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDatetime.DataPropertyName = "datetime";
            this.colDatetime.HeaderText = "DateTime";
            this.colDatetime.Name = "colDatetime";
            this.colDatetime.ReadOnly = true;
            this.colDatetime.Width = 5;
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
            // btnClearLog
            // 
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.Location = new System.Drawing.Point(373, 466);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 23);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Очистить";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.ClearLog_Click);
            // 
            // tpAbout
            // 
            this.tpAbout.Controls.Add(this.lVersion);
            this.tpAbout.Controls.Add(this.lProgramName);
            this.tpAbout.Controls.Add(this.pbLogo);
            this.tpAbout.Location = new System.Drawing.Point(4, 22);
            this.tpAbout.Name = "tpAbout";
            this.tpAbout.Size = new System.Drawing.Size(451, 492);
            this.tpAbout.TabIndex = 4;
            this.tpAbout.Text = "О программе";
            this.tpAbout.UseVisualStyleBackColor = true;
            // 
            // lVersion
            // 
            this.lVersion.AutoSize = true;
            this.lVersion.Location = new System.Drawing.Point(94, 338);
            this.lVersion.Name = "lVersion";
            this.lVersion.Size = new System.Drawing.Size(47, 13);
            this.lVersion.TabIndex = 2;
            this.lVersion.Text = "Версия:";
            // 
            // lProgramName
            // 
            this.lProgramName.AutoSize = true;
            this.lProgramName.Location = new System.Drawing.Point(94, 310);
            this.lProgramName.Name = "lProgramName";
            this.lProgramName.Size = new System.Drawing.Size(144, 13);
            this.lProgramName.TabIndex = 1;
            this.lProgramName.Text = "Конфигуратор Аспект СКД";
            // 
            // pbLogo
            // 
            this.pbLogo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pbLogo.Image")));
            this.pbLogo.Location = new System.Drawing.Point(37, 37);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(256, 256);
            this.pbLogo.TabIndex = 0;
            this.pbLogo.TabStop = false;
            // 
            // cbLogLevel
            // 
            this.cbLogLevel.Enabled = false;
            this.cbLogLevel.FormattingEnabled = true;
            this.cbLogLevel.Location = new System.Drawing.Point(327, 22);
            this.cbLogLevel.Name = "cbLogLevel";
            this.cbLogLevel.Size = new System.Drawing.Size(97, 21);
            this.cbLogLevel.TabIndex = 7;
            // 
            // lLogLevel
            // 
            this.lLogLevel.AutoSize = true;
            this.lLogLevel.Location = new System.Drawing.Point(250, 25);
            this.lLogLevel.Name = "lLogLevel";
            this.lLogLevel.Size = new System.Drawing.Size(75, 17);
            this.lLogLevel.TabIndex = 8;
            this.lLogLevel.Text = "Уровень лога";
            this.lLogLevel.UseCompatibleTextRendering = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 518);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(475, 530);
            this.Name = "SettingsForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Конфигуратор Аспект СКД";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SettingsForm_FormClosing);
            this.tabControl1.ResumeLayout(false);
            this.tpServerSettings.ResumeLayout(false);
            this.gbServiceWw.ResumeLayout(false);
            this.gbServiceWw.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tpControllersClients.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tpLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.tpAbout.ResumeLayout(false);
            this.tpAbout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tpControllersClients;
        private System.Windows.Forms.TabPage tpServerSettings;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox tbCatalog;
        private System.Windows.Forms.TextBox tbServer;
        private System.Windows.Forms.TextBox tbPassword;
        private System.Windows.Forms.TextBox tbUserid;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tbInstallFolder;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbClientPort;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tbCheckPeriod;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox tbControllerPort;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbCert;
        private System.Windows.Forms.ComboBox cbLocation;
        private System.Windows.Forms.ComboBox cbStore;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.TabPage tpLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.GroupBox gbServiceWw;
        private System.Windows.Forms.Button btnWwLog;
        private System.Windows.Forms.Button btnWwStop;
        private System.Windows.Forms.Button btnWwRestart;
        private System.Windows.Forms.Button btnWwStart;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label lServiceWw;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListView lvClients;
        private System.Windows.Forms.ListView lvHacs;
        private System.Windows.Forms.ColumnHeader colAddress;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colIp;
        private System.Windows.Forms.ColumnHeader colLogin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbConnectionTimeout;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDirection;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatetime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;
        private System.Windows.Forms.TabPage tpAbout;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lVersion;
        private System.Windows.Forms.Label lProgramName;
        private System.Windows.Forms.Label lLogLevel;
        private System.Windows.Forms.ComboBox cbLogLevel;
    }
}

