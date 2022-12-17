namespace WWInstaller.Forms
{
    partial class CheckForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.rbDeleteBoth = new System.Windows.Forms.RadioButton();
            this.rbDeleteProgram = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lOldVersion = new System.Windows.Forms.Label();
            this.lNewVersion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(411, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "Проверка на наличие установленных программ";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(374, 33);
            this.label3.TabIndex = 3;
            this.label3.Text = "Обнаружен установленный экземпляр программы. В процессе установки он будет удалён" +
    ". Выберите один из вариантов действий:";
            this.label3.Visible = false;
            // 
            // rbDeleteBoth
            // 
            this.rbDeleteBoth.AutoSize = true;
            this.rbDeleteBoth.Location = new System.Drawing.Point(23, 149);
            this.rbDeleteBoth.Name = "rbDeleteBoth";
            this.rbDeleteBoth.Size = new System.Drawing.Size(205, 17);
            this.rbDeleteBoth.TabIndex = 4;
            this.rbDeleteBoth.Text = "Удалить программу и базы данных";
            this.rbDeleteBoth.UseVisualStyleBackColor = true;
            this.rbDeleteBoth.Visible = false;
            // 
            // rbDeleteProgram
            // 
            this.rbDeleteProgram.AutoSize = true;
            this.rbDeleteProgram.Checked = true;
            this.rbDeleteProgram.Location = new System.Drawing.Point(23, 172);
            this.rbDeleteProgram.Name = "rbDeleteProgram";
            this.rbDeleteProgram.Size = new System.Drawing.Size(165, 17);
            this.rbDeleteProgram.TabIndex = 5;
            this.rbDeleteProgram.TabStop = true;
            this.rbDeleteProgram.Text = "Удалить только программу";
            this.rbDeleteProgram.UseVisualStyleBackColor = true;
            this.rbDeleteProgram.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Старая версия:";
            this.label2.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Новая версия:";
            this.label4.Visible = false;
            // 
            // lOldVersion
            // 
            this.lOldVersion.AutoSize = true;
            this.lOldVersion.Location = new System.Drawing.Point(111, 61);
            this.lOldVersion.Name = "lOldVersion";
            this.lOldVersion.Size = new System.Drawing.Size(10, 13);
            this.lOldVersion.TabIndex = 8;
            this.lOldVersion.Text = "-";
            this.lOldVersion.Visible = false;
            // 
            // lNewVersion
            // 
            this.lNewVersion.AutoSize = true;
            this.lNewVersion.Location = new System.Drawing.Point(111, 83);
            this.lNewVersion.Name = "lNewVersion";
            this.lNewVersion.Size = new System.Drawing.Size(10, 13);
            this.lNewVersion.TabIndex = 9;
            this.lNewVersion.Text = "-";
            this.lNewVersion.Visible = false;
            // 
            // CheckForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lNewVersion);
            this.Controls.Add(this.lOldVersion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.rbDeleteProgram);
            this.Controls.Add(this.rbDeleteBoth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Name = "CheckForm";
            this.Size = new System.Drawing.Size(1465, 738);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbDeleteBoth;
        private System.Windows.Forms.RadioButton rbDeleteProgram;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lOldVersion;
        private System.Windows.Forms.Label lNewVersion;
    }
}
