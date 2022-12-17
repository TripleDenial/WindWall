using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.HardwareAccessController
{
    public class WWHacId
    {
        public static int Length = 12;
        private byte[] id;

        public byte[] ID
        {
            get { return id; }
            set
            {
                id = new byte[Length];
                Buffer.BlockCopy(value, 0, id, 0, value.Length >= Length ? Length : value.Length);
            }
        }

        public WWHacId()
        {
            id = new byte[Length];
        }
        public WWHacId(byte[] _id) : this()
        {
            Buffer.BlockCopy(_id, 0, id, 0, _id.Length >= Length ? Length : _id.Length);
        }

        public override string ToString()
        {
            string str = "";
            foreach (byte b in id)
                str += b.ToString("X2");
            return str;
        }
        public override bool Equals(object obj)
        {
            if (GetType() == obj.GetType())
                return this == (WWHacId)obj;
            else
                return false;
        }
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
        public static bool operator ==(WWHacId id1, WWHacId id2)
        {
            byte[] hacid1 = id1?.id, hacid2 = id2?.id;
            if (hacid1 == null && hacid2 == null) return true;
            if ((hacid1 != null && hacid2 == null) || (hacid2 != null && hacid1 == null)) return false;
            if (hacid1.Length != hacid2.Length) return false;
            else for (int i = 0; i < hacid1.Length; i++)
                    if (hacid1[i] != hacid2[i])
                        return false;            
            return true;
        }
        public static bool operator !=(WWHacId id1, WWHacId id2)
        {
            return id1.id != id2.id;
        }
        public static WWHacId Parse(string src)
        {
            src = src.Replace("0x", "").Trim();
            if (src.Length % 2 != 0)
                src = "0" + src;
            byte[] newid = new byte[Length];
            for (int i = 0; i < Length && i * 2 < src.Length; i++)
            {
                newid[i] = Convert.ToByte(src.Substring(i * 2, 2), 16);
            }
            return new WWHacId(newid);
        }
    }
}
