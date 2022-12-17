using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace WWInstaller.Forms
{
    public partial class GreetingForm : BaseForm
    {
        public GreetingForm(DoneDelegate _done) : base(_done, true, false, true)
        {
            InitializeComponent();            
        }
        public override void Init()
        {
            if(!WWApp.InstallMode.HasFlag(InstallOptions.Install))
            {
                label1.Text = "Вас приветствует мастер удаления модуля сервера Аспект СКД";
                label2.Text = "Эта программа удалит модуль сервера Аспект СКД с вашего компьютера.";
                label3.Text = "Перед началом удаления рекомендуется закрыть все работающие приложения. Это позв" +
                    "олит программе установки обновить системные файлы без перезагрузки компьютера.";
            }
            else
            {
                label1.Text = "Вас приветствует мастер установки модуля сервера Аспект СКД";
                label2.Text = "Эта программа установит модуль сервера Аспект СКД на ваш компьютер.";
                label3.Text = "Перед началом установки рекомендуется закрыть все работающие приложения. Это позв" +
                    "олит программе установки обновить системные файлы без перезагрузки компьютера.";
            }
        }
    }
}
