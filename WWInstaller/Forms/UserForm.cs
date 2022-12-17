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
    public partial class UserForm : BaseForm
    {
        public UserForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();
        }
        public override void Init()
        {
            tbUsername.Text = Environment.UserDomainName + "\\" + Environment.UserName;
        }
        public override void Apply()
        {
            WWApp.ServiceUsername = tbUsername.Text;
            WWApp.ServicePassword = tbPassword.Text;
        }
    }
}
