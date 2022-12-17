using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WWInstaller.Forms
{
    public partial class ResultForm : BaseForm
    {
        public ResultForm(DoneDelegate _done) : base(_done, false, false, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {  
            if(!WWApp.InstallMode.HasFlag(InstallOptions.Install))
            {
                label1.Text = "Удаление модуля сервера завершено успешно!";
                cbStartConfigurator.Visible = false;
                cbStartConfigurator.Checked = false;
            }
                
        }

        private void StartConfigurator_CheckedChanged(object sender, EventArgs e)
        {
            WWApp.UseAutoStart = cbStartConfigurator.Checked;
        }
    }
}
