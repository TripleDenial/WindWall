using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;


namespace WWCoreLib.HardwareAccessController
{
    [Serializable]
    public class WWMessage : Dictionary <string,object>
    {
        private readonly List<byte[]> data;

        //properties
        public WWPurpose Type { get; set; }
        public WWPurpose ReceiptType { get { return GetReceiptType(Type); } }
        /// <summary>
        /// Represents # of this message among messages of the same type.
        /// </summary>        
        public uint Number { get; set; }
        public WWHacId DeviceId { get; set; }
        static public byte[] ProtocolVersion { get; } = new byte[] { 0, 0, 3, 8 };
        static public UInt32 HeaderSize { get; } = 26;

        public UInt32 DataSize
        {
            get
            {
                UInt32 dataSize = 0;
                foreach (byte[] item in data)
                    dataSize += (uint)item.Length;
                return dataSize;
            }
        }
        /// <summary>
        /// Gets full size of message in bytes.
        /// </summary>
        public uint FullSize { get { return HeaderSize + DataSize; } } 
        
        //constructor
        /// <summary>
        /// Creates WWMessage with predefined type. If type is not set, message will be HacStatus1 type.
        /// </summary>
        /// <param name="t">TYpe of WWMessage.</param>
        public WWMessage(WWPurpose t = WWPurpose.EventHacStatus, WWHacId _deviceId = null)
        {
            Type = t;
            DeviceId = _deviceId;            
            Number = 0;          
            data = new List<byte[]>();            
        }
        public WWMessage(byte[] src)
        {
            byte[] pv = WW.SubArray(ref src, 14, 4);
            
            Type = (WWPurpose)WW.ToUInt16(WW.SubArray(ref src, 0, 2));
            DeviceId = new WWHacId(WW.SubArray(ref src, 2, 12));
            Number = WW.ToUInt32(WW.SubArray(ref src, 18, 4));
            data = new List<byte[]>();
            Add("size", WW.ToUInt32(WW.SubArray(ref src, 22, 4)));
            if (Type == (WWPurpose)4118)
                Type = WWPurpose.ReplyHacRunning;
            if (pv[0] == ProtocolVersion[0] && pv[1] == ProtocolVersion[1]
                && pv[2] == ProtocolVersion[2] && pv[3] == ProtocolVersion[3])
                WWMessageLib.Parse(this, src);
            else
                Type = (WWPurpose)((ushort)Type | (1 << 15));
                //throw new Exception("Protocol version mismatch!");            
        }
        
        //public methods
        /// <summary>
        /// Puts WWMessage including bytes of header and data into WWPackets.
        /// </summary>
        /// <returns>Array of WWPackets containing encapsulated WWMessage.</returns>
        public byte[] ToBytes(bool includeHeader = true)
        {
            uint dataSize = DataSize;
            byte[] bytes = new byte[includeHeader ? dataSize + HeaderSize : dataSize];
            int offset = 0;
            if (includeHeader)
            {
                Buffer.BlockCopy(WW.ToBigEndian((UInt16)Type), 0, bytes, 0, 2);
                Buffer.BlockCopy(DeviceId.ID,0,bytes,2,12);
                Buffer.BlockCopy(ProtocolVersion,0,bytes,14,4);
                Buffer.BlockCopy(WW.ToBigEndian(Number), 0, bytes, 18, 4);
                Buffer.BlockCopy(WW.ToBigEndian(dataSize), 0, bytes, 22, 4);
                offset += (int)HeaderSize;
            }
            foreach (byte[] item in data)
            {
                Buffer.BlockCopy(item, 0, bytes, offset, item.Length);
                offset += item.Length;
            }
            return bytes;
        }
        public byte[][] GetData()
        {
            return data.ToArray();
        }
        public int AddData(params byte[] item)
        {
            if (item != null && item.Length > 0)
                data.Add(item);
            return data.Count - 1;
        }
        public object AddParameter(string name, object val, params byte[] item)
        {
            Add(name, val);
            if(item != null && item.Length > 0)
                data.Add(item);
            return this[name];
        }
        public void ClearData()
        {
            data.Clear();
        }
        public Dictionary<string,object> CloneDictionary()
        {
            return new Dictionary<string, object>(this);
        }
        public WWMessage GetReceipt()
        {
            return new WWMessage(GetReceiptType(Type), DeviceId) { Number = Number + 1 };
        }
        public static WWPurpose GetReceiptType(WWPurpose t)
        {
            UInt16 rt = (UInt16)t;
            rt = (UInt16)((rt & 65473) | 16);
            return (WWPurpose)rt;
        }
        public static WWPurpose GetInitialType(WWPurpose rt)
        {
            UInt16 t = (UInt16)((UInt16)rt | 6);
            if (Enum.IsDefined(typeof(WWPurpose), rt))            
                throw new Exception("Undefined purpose type!");            
            else
            {
                if (Enum.IsDefined(typeof(WWPurpose), t))
                    t = (UInt16)((t | 34) & 65519);
                else
                    t = (UInt16)(((UInt16)rt | 42) & 65519);
            }
            if (!Enum.IsDefined(typeof(WWPurpose), t))
                throw new Exception("Undefined purpose type!");
            return (WWPurpose)t;
        }
        public static WWPurpose ResolveType(WWMessage msg)
        {
            if (msg.Type == WWPurpose.EventHacPoint)
            {
                if ((byte)msg["event"] == 7) return WWPurpose.EventArmPointBreak;
                else if ((byte)msg["event"] == 8) return WWPurpose.EventArmPointHolddown;
            }
            else if (msg.Type == WWPurpose.EventImsPass)
            {
                BitArray flags = (BitArray)msg["flags"];
                if (!flags[4] && flags[1])
                    return flags[3] ? WWPurpose.EventArmPointDenyExit : WWPurpose.EventArmPointDenyEnter;                
                else if (!flags[4] && !flags[1])
                    return flags[3] ? WWPurpose.EventArmPointGrantExit : WWPurpose.EventArmPointGrantEnter;
            }
            return msg.Type;
        }

        public override string ToString()
        {
            return ToString(false, false);            
        }
        public string ToString(bool data_only, bool expand)
        {
            StringBuilder str = new StringBuilder();
            if(!data_only)
                str.Append(Number.ToString()).Append(" Message. Type: ").Append(Type.ToString()).Append(". Size: ")
                    .Append(FullSize.ToString()).Append(". From: ").Append(WW.ToString(DeviceId.ID));
            if (expand)
                WW.DictionaryToString(this, str);
            else
            {
                bool empty = true;
                foreach (byte[] bytes in data)
                {
                    str.Append(empty ? " [" : "|").Append(bytes.Length < 128 ? WW.ToString(bytes) : "[" + bytes.Length.ToString() + "b]");
                    empty = false;
                }
                if (!empty) str.Append("]");                
            }
            str.Append("\r\n");
            return str.ToString();
        }
         
    }
}
