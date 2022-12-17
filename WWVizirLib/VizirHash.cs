using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace WWVizirLib
{
    public static class VizirHash
    {
        public static byte[] GetMD5(byte[] src)
        {
            MD5 hasher = MD5.Create();
            return hasher.ComputeHash(src);
        }

        public static string GetMD5String(byte[] src)
        {
            byte[] hashBytes = GetMD5(src);
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
                res.Append(string.Format("{0:x2}", hashBytes[i]));
            return res.ToString();
        }

        public static string GenerateAlternateId(byte[] src)
        {
            byte[] hashBytes = SHA1.Create().ComputeHash(src);
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < 16; i++)
            {
                res.Append(string.Format("{0:x2}", hashBytes[i]));
                if (i == 3 || i == 5 || i == 7 || i == 9)
                    res.Append("-");
            }                
            return res.ToString();
        }

        public static string GenerateAlternateId(string src)
        {
            return GenerateAlternateId(Encoding.UTF8.GetBytes(src));
        }

        public static string GenerateBoundary(string src)
        {
            byte[] hashBytes = SHA1.Create().ComputeHash(Encoding.UTF8.GetBytes(src));
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                res.Append(string.Format("{0:x2}", hashBytes[i]));                
            }
            return res.ToString();
        }
    }
}
