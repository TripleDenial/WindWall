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
    public delegate void DoneDelegate(BaseForm sender, params object[] options);

    public partial class BaseForm : UserControl
    {
        protected DoneDelegate Done;
        public bool AllowQuit { get; private set; }
        public bool AllowPrev { get; private set; }
        public bool AllowNext { get; private set; }

        public BaseForm()
        {
            InitializeComponent();
            //Dock = DockStyle.Fill;
            Done = null;
            AllowNext = false;
            AllowPrev = false;
            AllowQuit = false;
        }
        public BaseForm(DoneDelegate done, bool allowNext, bool allowPrev, bool allowQuit)
        {
            InitializeComponent();
            Dock = DockStyle.Fill;
            Done = done;
            AllowNext = allowNext;
            AllowPrev = allowPrev;
            AllowQuit = allowQuit;
        }

        public virtual void Init()
        {
        }
        public virtual void Apply()
        {
        }
    }
}
