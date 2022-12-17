using System.Collections.Generic;

namespace WWCoreLib.HardwareAccessController
{
    public static class WWBuffer
    {
        private static Dictionary<WWConnection, Queue<WWMessage>> buffer = new Dictionary<WWConnection, Queue<WWMessage>>();
        public static WWServer Server { get; set; }

        public static bool IsBufferEmpty(WWConnection con)
        {
            if (!buffer.ContainsKey(con)) return true;
            return buffer[con].Count == 0;
        }    

        public static void AddConnection(WWConnection con)
        {
            if (!buffer.ContainsKey(con)) buffer.Add(con, new Queue<WWMessage>());
        }        
        public static void DelConnection(WWConnection con)
        {
            if (buffer.ContainsKey(con)) buffer.Remove(con);                      
        }

        public static void PutMessage(WWMessage msg, params WWConnection[] cons)
        {
            foreach (WWConnection con in cons)            
                if (buffer.ContainsKey(con))
                    buffer[con].Enqueue(msg);                    
        }           
        public static void SendMessage(params WWConnection[] cons)
        {
            if (Server == null) return;
            foreach (WWConnection con in cons)
                if (buffer[con].Count > 0)
                {
                    WWMessage msg = buffer[con].Dequeue();
                    msg.DeviceId = ((WWContext)con.Context).HacID;
                    Server.Send(msg, con);
                }
        }

        /*public static WWConnection[] GetConnections()
        {
            WWConnection[] cons = new WWConnection[buffer.Keys.Count];
            int i = 0;
            foreach(WWConnection con in buffer.Keys)            
                cons[i++] = con;
            return cons;
        }*/
        /*public static void SendMessages(params WWConnection[] cons)
        {
            if (serverHac == null) return;
            foreach (WWConnection con in cons)            
                lock(buffer[con].SyncRoot)
                {
                    foreach(WWMessage msg in buffer[con])                    
                        serverHac.Send(msg.ToBytes(), con);
                    buffer[con].Clear();
                }            
        }*/
        /*public static WWConnection GetConnectionByControllerID(int id)
        {
            WWConnection connection = null;
            lock (buffer.Keys)
            {
                foreach(WWConnection con in buffer.Keys)                
                    if (((WWContext)con.Context).ControllerID == id)
                        connection = con;                
            }
            return connection;
        }*/

    }
}
