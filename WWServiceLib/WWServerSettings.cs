using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Win32;
using WWCoreLib.Cryptography;

namespace WWCoreLib
{
    public class WWServerSettings
    {
        static RegistryKey ww = null;
        static RegistryKey srv = null;

        static WWServerSettings()
        {
            try
            {
                ww = Registry.LocalMachine.OpenSubKey("Software", true).CreateSubKey("WindWall");
                srv = ww.CreateSubKey("ServerSettings");
                CheckValues();
            }
            catch(Exception ex)
            {
                ex.Source = ex.Source;
            }            
        }

        private static void CheckValues()
        {
            if (srv.GetValue("CertificateStore") == null) srv.SetValue("CertificateStore", 5);
            if (srv.GetValue("CertificateLocation") == null) srv.SetValue("CertificateLocation", 2);
            if (srv.GetValue("Certificate") == null) srv.SetValue("Certificate", "");
            if (srv.GetValue("InstallFolder") == null) srv.SetValue("InstallFolder", "C:\\Program Files\\AspectSKD");            
            if (srv.GetValue("DBServerAddress") == null) srv.SetValue("DBServerAddress", "localhost");
            if (srv.GetValue("DBUserID") == null) srv.SetValue("DBUserID", "sa");
            if (srv.GetValue("DBPassword") == null) srv.SetValue("DBPassword", WWEncryptor.StringEncrypt("","WindWall"));
            if (srv.GetValue("DBCatalog") == null) srv.SetValue("DBCatalog", "AspectSKD");
            if (srv.GetValue("ConnectionTimeout") == null) srv.SetValue("ConnectionTimeout", 10000);            
            if (srv.GetValue("ConnectionCheckPeriod") == null) srv.SetValue("ConnectionCheckPeriod", 100);
            if (srv.GetValue("ConnectionPortForClients") == null) srv.SetValue("ConnectionPortForClients", 18080);
            if (srv.GetValue("ConnectionPortForControllers") == null) srv.SetValue("ConnectionPortForControllers", 18081);
            if (srv.GetValue("ProtocolVersion") == null) srv.SetValue("ProtocolVersion", 25);
            if (srv.GetValue("LogLevel") == null) srv.SetValue("LogLevel",10);
        }

        static public int CertificateStore
        {
            get { return srv == null ? -1 : Convert.ToInt32(srv.GetValue("CertificateStore")); }
            set { if( srv != null) srv.SetValue("CertificateStore", value); }
        }
        static public int CertificateLocation
        {
            get { return srv == null ? -1 : Convert.ToInt32(srv.GetValue("CertificateLocation")); }
            set { if (srv != null) srv.SetValue("CertificateLocation", value); }
        }
        static public string Certificate
        {
            get { return srv == null ? "" : (string)srv.GetValue("Certificate"); }
            set { if (srv != null) srv.SetValue("Certificate", value); }
        }
        static public string InstallFolder
        {
            get { return srv == null ? "" : (string)srv.GetValue("InstallFolder"); }
            set { if (srv != null) srv.SetValue("InstallFolder", value); }
        }        
        static public string DBServerAddress
        {
            get { return srv == null ? "" : (string)srv.GetValue("DBServerAddress"); }
            set { if (srv != null) srv.SetValue("DBServerAddress", value); }
        }
        static public string DBUserID
        {
            get { return srv == null ? "" : (string)srv.GetValue("DBUserID"); }
            set { if (srv != null) srv.SetValue("DBUserID", value); }
        }
        static public string DBPassword
        {
            get { return srv == null ? "" : WWEncryptor.StringDecrypt((string)srv.GetValue("DBPassword"), "WindWall"); }
            set { if (srv != null) srv.SetValue("DBPassword", WWEncryptor.StringEncrypt(value,"WindWall")); }
        }
        static public string DBCatalog
        {
            get { return srv == null ? "" : (string)srv.GetValue("DBCatalog"); }
            set { if (srv != null) srv.SetValue("DBCatalog", value); }
        }
        static public ushort ConnectionTimeout
        {
            get { return srv == null ? (ushort)0 : Convert.ToUInt16(srv.GetValue("ConnectionTimeout")); }
            set { if (srv != null) srv.SetValue("ConnectionTimeout", value); }
        }        
        static public ushort ConnectionCheckPeriod
        {
            get { return srv == null ? (ushort)0 : Convert.ToUInt16(srv.GetValue("ConnectionCheckPeriod")); }
            set { if (srv != null) srv.SetValue("ConnectionCheckPeriod", value); }
        }
        static public ushort ConnectionPortForClients
        {
            get { return srv == null ? (ushort)0 : Convert.ToUInt16(srv.GetValue("ConnectionPortForClients")); }
            set { if (srv != null) srv.SetValue("ConnectionPortForClients", value); }
        }
        static public ushort ConnectionPortForControllers
        {
            get { return srv == null ? (ushort)0 : Convert.ToUInt16(srv.GetValue("ConnectionPortForControllers")); }
            set { if (srv != null) srv.SetValue("ConnectionPortForControllers", value); }
        }
        static public UInt32 ProtocolVersion
        {
            get { return srv == null ? 0 : Convert.ToUInt32(srv.GetValue("ProtocolVersion")); }
            set { if (srv != null) srv.SetValue("ProtocolVersion", value); }
        }

        static public LogLevel LogLevel
        {
            get { return srv == null ? LogLevel.Base : (LogLevel)Convert.ToInt32(srv.GetValue("LogLevel")); }
            set { if (srv != null) srv.SetValue("LogLevel", (int)value); }
        }
    }
}
