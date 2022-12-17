using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace InstaLib
{
    public class CertificateManager
    {
        public static void InstallPfxCertificate(string filePath, string storeName, string password, bool onlyKey = false)
        {
            try
            {
                if (filePath.Length == 0 || storeName.Length == 0 || password.Length == 0) return;
                if (onlyKey)
                {
                    Process keyProcess = new Process();
                    keyProcess.StartInfo.Arguments = "-f -p " + password + " -importpfx " + storeName + " \"" + filePath + "\" NoCert";
                    keyProcess.StartInfo.FileName = "certutil";
                    keyProcess.StartInfo.Verb = "runas";
                    keyProcess.StartInfo.CreateNoWindow = true;
                    keyProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    keyProcess.Start();
                }
                else
                {
                    Process certProcess = new Process();
                    certProcess.StartInfo.Arguments = "-f -p " + password + " -importpfx " + storeName + " \"" + filePath + "\"";
                    certProcess.StartInfo.FileName = "certutil";
                    certProcess.StartInfo.Verb = "runas";
                    certProcess.StartInfo.CreateNoWindow = true;
                    certProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                    certProcess.Start();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public static void DeleteCertificate(string certId, string storeName)
        {
            try
            {
                Process deleteProcess = new Process();
                deleteProcess.StartInfo.Arguments = "-f -delstore " + storeName + " " + certId;
                deleteProcess.StartInfo.FileName = "certutil";
                deleteProcess.StartInfo.Verb = "runas";
                deleteProcess.StartInfo.CreateNoWindow = true;
                deleteProcess.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                deleteProcess.Start();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
