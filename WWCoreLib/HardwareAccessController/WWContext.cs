using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WWCoreLib.HardwareAccessController;

namespace WWCoreLib.HardwareAccessController
{
    public class WWContext
    {
        public byte[] Buffer;
        public int ControllerID { get; set; }
        public uint Counter { get; set; }
        public WWHacId HacID { get; set; }
        public WWWaitingList Waiting { get; }
        //private Dictionary<WWMessageType,uint> messageCounter;

        public WWContext () {
            Counter = 0;
            ControllerID = 0;
            HacID = null;
            Waiting = new WWWaitingList();
            Buffer = Array.Empty<byte>();
        }
        public uint AddCount() {
            return ++Counter;
        }
        
        public List<WWMessage> MessagesFromBytes(byte[] src)
        {
            List<WWMessage> msgs = new List<WWMessage>();
            while (src != null && src.Length > 0)
            {
                Buffer = WW.ConcatArrays(Buffer, src);
                if (Buffer.Length < WWMessage.HeaderSize)
                {
                    Buffer = Array.Empty<byte>();
                    break;
                }
                uint size = WW.ToUInt32(WW.SubArray(ref Buffer, 22, 4)) + WWMessage.HeaderSize;
                if (size <= Buffer.Length)
                {
                    WWMessage msg = new WWMessage(WW.SubArray(ref Buffer, 0, size));
                    msgs.Add(msg);
                    src = WW.SubArray(ref Buffer, size, (uint)Buffer.Length - size);
                    Buffer = Array.Empty<byte>();
                }
                else
                    break;
            }
            /*if (Buffer.Length > 1)
            {
                int i = 2;
            }*/
            return msgs;
        }
    }

    
}
