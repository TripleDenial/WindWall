using System.ServiceProcess;
using WWServiceLib;

namespace WindWallServer
{
    public partial class WWService : ServiceBase
    {
        private WWInstance inst = null;

        // Service Methods 
        /// <summary>
        /// Standart contructor.
        /// </summary>
        public WWService()
        {
            InitializeComponent();
            inst = new WWInstance();
        }

        /// <summary>
    /// Performs service starting.
    /// </summary>
    /// <param name="args"></param>
        protected override void OnStart(string[] args)
        {
            //Thread.Sleep(50000);
            inst.Start();
        }

        /// <summary>
        /// Initiates server stop.
        /// </summary>
        protected override void OnStop()
        {
            inst.Stop();
        }
    }
       
}
