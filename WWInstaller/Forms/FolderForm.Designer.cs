namespace WWInstaller.Forms
{
    partial class FolderForm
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBrowse = new System.Windows.Forms.Button();
            this.tbFolderPath = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lDriveLetter = new System.Windows.Forms.Label();
            this.lSpaceRequired = new System.Windows.Forms.Label();
            this.lSpaceFree = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(342, 122);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnBrowse.TabIndex = 9;
            this.btnBrowse.Text = "Обзор";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.Browse_Click);
            // 
            // tbFolderPath
            // 
            this.tbFolderPath.Location = new System.Drawing.Point(23, 124);
            this.tbFolderPath.Name = "tbFolderPath";
            this.tbFolderPath.ReadOnly = true;
            this.tbFolderPath.Size = new System.Drawing.Size(313, 20);
            this.tbFolderPath.TabIndex = 8;
            this.tbFolderPath.Text = "C:\\Program Files\\AspectSKD";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(433, 38);
            this.label2.TabIndex = 7;
            this.label2.Text = "В выбранный каталог будут помещены все файлы необходимые для работы модуля сервер" +
    "а ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(339, 19);
            this.label1.TabIndex = 6;
            this.label1.Text = "Выберите каталог для установки программы";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 152);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(162, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Требуется свободного места: ";
            // 
            // lDriveLetter
            // 
            this.lDriveLetter.AutoSize = true;
            this.lDriveLetter.Location = new System.Drawing.Point(20, 170);
            this.lDriveLetter.Name = "lDriveLetter";
            this.lDriveLetter.Size = new System.Drawing.Size(152, 13);
            this.lDriveLetter.TabIndex = 11;
            this.lDriveLetter.Text = "Свободного места на диске ";
            // 
            // lSpaceRequired
            // 
            this.lSpaceRequired.AutoSize = true;
            this.lSpaceRequired.Location = new System.Drawing.Point(188, 152);
            this.lSpaceRequired.Name = "lSpaceRequired";
            this.lSpaceRequired.Size = new System.Drawing.Size(10, 13);
            this.lSpaceRequired.TabIndex = 12;
            this.lSpaceRequired.Text = "-";
            // 
            // lSpaceFree
            // 
            this.lSpaceFree.AutoSize = true;
            this.lSpaceFree.Location = new System.Drawing.Point(188, 170);
            this.lSpaceFree.Name = "lSpaceFree";
            this.lSpaceFree.Size = new System.Drawing.Size(10, 13);
            this.lSpaceFree.TabIndex = 13;
            this.lSpaceFree.Text = "-";
            // 
            // FolderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lSpaceFree);
            this.Controls.Add(this.lSpaceRequired);
            this.Controls.Add(this.lDriveLetter);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.tbFolderPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FolderForm";
            this.Size = new System.Drawing.Size(440, 205);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox tbFolderPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lDriveLetter;
        private System.Windows.Forms.Label lSpaceRequired;
        private System.Windows.Forms.Label lSpaceFree;
    }
}
