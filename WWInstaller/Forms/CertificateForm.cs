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
    public partial class CertificateForm : BaseForm
    {
        public CertificateForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {            
        }
        public override void Apply()
        {
            WWApp.CertificatePath = tbCertPath.Text;
        }

        // control handlers
        private void Browse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
                Controls.Find("tbCertPath", false)[0].Text = ofd.FileName;
        }
    }
}
