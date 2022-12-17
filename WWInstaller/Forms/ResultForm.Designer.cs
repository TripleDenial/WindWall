namespace WWInstaller.Forms
{
    partial class ResultForm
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
            this.cbStartConfigurator = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(356, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Установка модуля сервера завершена успешно!";
            // 
            // cbStartConfigurator
            // 
            this.cbStartConfigurator.AutoSize = true;
            this.cbStartConfigurator.Checked = true;
            this.cbStartConfigurator.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbStartConfigurator.Location = new System.Drawing.Point(23, 98);
            this.cbStartConfigurator.Name = "cbStartConfigurator";
            this.cbStartConfigurator.Size = new System.Drawing.Size(152, 17);
            this.cbStartConfigurator.TabIndex = 4;
            this.cbStartConfigurator.Text = "Запустить конфигуратор";
            this.cbStartConfigurator.UseVisualStyleBackColor = true;
            this.cbStartConfigurator.CheckedChanged += new System.EventHandler(this.StartConfigurator_CheckedChanged);
            // 
            // ResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbStartConfigurator);
            this.Controls.Add(this.label1);
            this.Name = "ResultForm";
            this.Size = new System.Drawing.Size(1440, 738);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbStartConfigurator;
    }
}
