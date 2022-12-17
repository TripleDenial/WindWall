using System;
using System.ServiceProcess;
using WWCoreLib;

namespace WindWallServer
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            try
            {
                WW.DuplicateCheck();
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                    new WWService()
                };
                ServiceBase.Run(ServicesToRun);
            }
            catch (Exception ex)
            {
                WWLogger.LogThis("WindWallServer", ex.Message, ex.StackTrace);
            }
        }
    }
}
