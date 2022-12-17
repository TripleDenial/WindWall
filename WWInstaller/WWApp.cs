using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWInstaller
{
    class WWApp
    {
        // Installation Parameters
        public static InstallOptions InstallMode { get; set; } = InstallOptions.Default;
        public static string MainFileName { get; set; } = "";
        public static string UninstallFileName { get; set; } = "WWUInst.exe";
        public static string CertificatePath { get; set; } = "";        
        public static string DatabaseServer { get; set; } = "localhost";
        public static ushort DatabasePort { get; set; } = 1433;
        public static string DatabaseUsername { get; set; } = "sa";
        public static string DatabasePassword { get; set; } = "";
        public static string AssemblyName { get; set; } = "";
        public static string ProgramName { get; set; } = "WindWall";
        public static string ServiceUsername { get; set; } = "";
        public static string ServicePassword { get; set; } = "";
        public static string AutoRunName { get; set; } = "wwsc";
        public static string AutoRunFile { get; set; } = "";
        public static bool UseAutoStart { get; set; } = true;

        // Work Values
        public static string Certificate { get; set; } = "";
        public static int CertificateStore { get; set; } = 5;
        public static int CertificateLocation { get; set; } = 2;
        public static string DatabaseCatalog { get; set; } = "AspectSKD";
        public static string InstallFolder { get; set; } = "";
        public static ushort ConnectionTimeout { get; set; } = 10000;
        public static ushort ConnectionCheckPeriod { get; set; } = 100;
        public static ushort ConnectionPortForClients { get; set; } = 18080;
        public static ushort ConnectionPortForControllers { get; set; } = 18081;
        public static int ProtocolVersion { get; set; } = 25;

        // Program Infomation
        public static string Guid { get; set; } = "";
        public static string DisplayName { get; set; } = "";
        public static string DisplayIcon { get; set; } = "";
        public static string DisplayVersion { get; set; } = "";
        public static int EstimatedSize { get; set; } = 0;
        public static string InstallDate { get { return DateTime.Now.ToString("yyyyMMdd"); } }
        public static string Language { get; set; } = "";
        public static string ModifyPath { get; set; } = "";
        public static string Publisher { get; set; } = "";
        public static string SourceDir { get; set; } = "";
        public static string UninstallString { get; set; } = "";
        public static int Version { get; set; } = 0;
        public static int VersionMinor { get; set; } = 0;
        public static int VersionMajor { get; set; } = 0;
        public static int VersionOld { get; set; } = 0;

        // Add and Remove Programs
        public static string ArpHelpLink { get; set; } = "";
        public static string ArpHelpTelephone { get; set; } = "";
        public static string ArpInstallLocation { get; set; } = "";
        public static string ArpUrlInfoAbout { get; set; } = "";
        public static string ArpUrlUpdateInfo { get; set; } = "";
        public static string ArpAuthorizedCdPrefix { get; set; } = "";
        public static string ArpComments { get; set; } = "";
        public static string ArpContact { get; set; } = "";
        public static string ArpReadme { get; set; } = "";
        public static string MsiArpSettingsIdentifier { get; set; } = "";

        // Files
        public static Dictionary<string, byte[]> Files { get; } = new Dictionary<string, byte[]>();
        public static List<string> Directories { get; } = new List<string>();
    }

    [Flags]
    public enum InstallOptions : Int32
    {
        Nothing = 0,
        Install = 0x00000001,
        Uninstall = 0x00000002,
        InstallFiles = 0x00000100,
        DeleteFiles = 0x00000200,
        InstallCertificate = 0x00000400,
        DeleteCertificate = 0x00000800,
        InstallDatabase = 0x00001000,
        DeleteDatabase = 0x00002000,
        FillRegistry = 0x00004000,
        ClearRegistry = 0x00008000,
        InstallService = 0x00010000,
        DeleteService = 0x00020000,
        CreateTask = 0x00040000,
        DeleteTask = 0x00080000,
        CreateShortcuts = 0x00100000,
        DeleteShortcuts = 0x00200000,
        Default = ( Install | Uninstall | InstallFiles | DeleteFiles |
            InstallCertificate | DeleteCertificate | InstallDatabase | DeleteDatabase | 
            FillRegistry | ClearRegistry | InstallService | DeleteService | 
            CreateTask | DeleteTask | CreateShortcuts | DeleteShortcuts)
    }
}
