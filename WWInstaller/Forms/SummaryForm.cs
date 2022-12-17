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
    public partial class SummaryForm : BaseForm
    {
        public SummaryForm(DoneDelegate _goToNext) : base(_goToNext, true, true, true)
        {
            InitializeComponent();            
        }
        
        public override void Init()
        {
            if(WWApp.InstallMode.HasFlag(InstallOptions.Uninstall))
            {
                tbSummary.Text += "Установленный экземпляр программы будет удалён ";
                if (WWApp.InstallMode.HasFlag(InstallOptions.DeleteDatabase))
                    tbSummary.Text += "вместе с базой данных.\r\n";
                else
                    tbSummary.Text += "с сохранением базы данных.\r\n";
            }
            if(WWApp.InstallMode.HasFlag(InstallOptions.Install))
            {
                tbSummary.Text += "Файл сертификата: " + WWApp.CertificatePath + "\r\n";
                tbSummary.Text += "Каталог программы: " + WWApp.ArpInstallLocation + "\r\n";
                if (WWApp.InstallMode.HasFlag(InstallOptions.InstallDatabase))
                {
                    tbSummary.Text += "Сервер базы данных: " + WWApp.DatabaseServer + ":" + WWApp.DatabasePort + "\r\n";
                    tbSummary.Text += "Администратор сервера базы данных: " + WWApp.DatabaseUsername + "\r\n";
                }
                tbSummary.Text += "Учётная запись службы: " + WWApp.ServiceUsername + "\r\n";
            }
            if (tbSummary.Text.Length == 0)
                Done(this);
        }        
    }
}
