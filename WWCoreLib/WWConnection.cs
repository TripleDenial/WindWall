using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Threading;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;

namespace WWCoreLib
{
    /// <summary>
    /// Represents secure TCP/IP connection over network.
    /// </summary>
    public class WWConnection : ConcurrentQueue<WWAction> {
        private int bufferSize;
        private TcpClient client;
        private Thread workThread;
        private string localAddress;
        private string localPort;
        private string remoteAddress;
        private string remotePort;

        /// <summary>
        /// Initializes the new instance of Connection class.
        /// </summary>
        public WWConnection(int timeout,int buffer = 1280000) : base()
        {
            client = null;
            SecureStream = null;
            workThread = null;
            localAddress = "";
            localPort = "";
            remoteAddress = "";
            remotePort = "";
            bufferSize = buffer;
            TimeOut = new System.Timers.Timer(timeout) { AutoReset = true };
            TimeOut.Elapsed += TimeOutElapsed;            
        }

        /// <summary>
        /// Initializes the new instance of Connection class.
        /// </summary>
        public WWConnection(TcpClient tcpclient, int timeout, int buffer = 1280) : base()
        {
            client = tcpclient;
            SecureStream = null;
            workThread = null;
            bufferSize = buffer;           
            FillAddressesAndPorts();
            TimeOut = new System.Timers.Timer(timeout);
            TimeOut.Elapsed += TimeOutElapsed;
            IsReadInQueue = false;
        }

        /// <summary>
        /// Returns the string that represents the current object.
        /// </summary>
        /// <returns>Result string containing remote address and port of the connection.</returns>
        public override string ToString()
        {
            return remoteAddress + ":" + remotePort;
        }

        /// <summary>
        /// Used to define private variables about IP addresses and ports.
        /// </summary>
        private void FillAddressesAndPorts()
        {
            localAddress = ((IPEndPoint)client.Client.LocalEndPoint).Address.ToString();
            localPort = ((IPEndPoint)client.Client.LocalEndPoint).Port.ToString();
            remoteAddress = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
            remotePort = ((IPEndPoint)client.Client.RemoteEndPoint).Port.ToString();
        }

        #region Properties

        /// <summary>
        /// Gets the TcpClient object used by this connection.
        /// </summary>
        public TcpClient Client
        {
            get { return client; }
            set
            {
                client = value;
                if (value != null) FillAddressesAndPorts();
            }
        }

        /// <summary>
        /// Gets the secure stream used for data exchange within this connection.
        /// </summary>
        public SslStream SecureStream { get; set; }

        /// <summary>
        /// Gets or sets the thread used to process this connection.
        /// </summary>
        public Thread WorkThread
        {
            get { return workThread; }
            set
            {
                workThread = value;
                workThread.Name = "CT_" + remoteAddress + "_" + remotePort;
            }
        }

        /// <summary>
        /// Gets or sets the number of bytes of data received from stream in one read.
        /// </summary>
        public int BufferSize
        {
            get { return bufferSize; }
            set { bufferSize = value > 0 ? value : bufferSize; }
        }

        /// <summary>
        /// Returns true of inner TcpClient is still connected to remote IPEndPoint, otherwise - false.
        /// </summary>
        public bool IsConnected {
            get {
                try {
                    if (Client == null) return false;
                    return !(Client.Client.Poll(10, SelectMode.SelectRead) && Client.Client.Available == 0);
                } catch (SocketException ex) {
                    return ex.NativeErrorCode.Equals(10060) || ex.NativeErrorCode.Equals(10035);
                } catch (Exception ex) {
                    ex.Source = ex.Source;
                    return false;
                }
            }
        }

        /// <summary>
        /// Any object providing information about this connection.
        /// </summary>
        public object Context { get; set; }

        /// <summary>
        /// Is TRUE if actions queue contains at least one read action, otherwise - false.
        /// </summary>
        public bool IsReadInQueue { get; set; }

        /// <summary>
        /// Timer used to define if connection is inactive and doesn't perform data exchange for a certain time.
        /// </summary>
        public System.Timers.Timer TimeOut { get; set; }

        /// <summary>
        /// Gets the IP address and port of local IPEndPoint.
        /// </summary>
        public string Local {
            get {
                if (localAddress.Length > 0) return localAddress + (localPort.Length > 0 ? ":" + localPort : "");
                else return "Undefined";
            }
        }

        /// <summary>
        /// Gets the IP address and port of remote IPEndPoint.
        /// </summary>
        public string Remote
        {
            get
            {
                if (remoteAddress.Length > 0) return remoteAddress + (remotePort.Length > 0 ? ":" + remotePort : "");
                else return "Undefined";
            }
        }

        /// <summary>
        /// Gets the IP address of remote IPEndPoint.
        /// </summary>
        public string RemoteIp
        {
            get
            {
                if (remoteAddress.Length > 0) return remoteAddress;
                else return "";
            }
        }

        /// <summary>
        /// Get DNS name of remote host. Returns IP address if resolution failed.
        /// </summary>
        public string RemoteName {
            get {
                if (string.IsNullOrEmpty(remoteAddress)) return "";
                try {
                    return Dns.GetHostEntry(remoteAddress).HostName;
                } catch (Exception ex) {
                    ex.Source = ex.Source;
                    return remoteAddress;
                }
            }
        }
        
        #endregion

        #region DataExchange

        /// <summary>
        /// Reads available data from connection socket and returns string up to END OF FILE marker.
        /// </summary>
        /// <returns>String representing received data.</returns>
        public object PerformRead() {
            try {
                BinaryFormatter bf = new BinaryFormatter();
                object data = bf.Deserialize(SecureStream);
                return data;
            } catch (SerializationException ex) {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Reads bytes from connection socket and returns read data up to buffer size.
        /// </summary>
        /// <returns>String representing received data.</returns>
        public byte[] PerformReadBytes()
        {
            try
            {
                /*byte[] data = new byte[bufferSize];
                int done = 0;
                while(client.Client.Available > 0)
                {
                    done += stream.Read(data, done, bufferSize-done);
                    if (done == bufferSize)
                        break;
                }                             
                if(done < bufferSize) Array.Resize(ref data, done);            
                return data;*/

                byte[] buffer = new byte[bufferSize], result = new byte[0];
                int done = -1;
                do
                {
                    if (client.Client.Available <= 0) break;
                    done = SecureStream.Read(buffer, 0, buffer.Length);
                    if (done > 0)
                    {
                        int start = result.Length;
                        Array.Resize(ref result, start + done);
                        Buffer.BlockCopy(buffer, 0, result, start, done);
                    }
                } while (done != 0);
                return result;
            }
            catch (Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                WWLogger.ReportLive(ex.Message, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Sends data to the remote point of connection using SSL stream.
        /// </summary>
        /// <param name="data">Data to send.</param>
        public void PerformWrite(object data)
        {
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(SecureStream, data);
            SecureStream.Flush();
        }

        /// <summary>
        /// Sends byte array to the remote point of connection using SSL stream.
        /// </summary>
        /// <param name="data">Data to send.</param>
        public void PerformWriteBytes(byte[] data)
        {
            SecureStream.Write(data);
            SecureStream.Flush();
        }

        #endregion
                
        #region FinishingConnection

        /// <summary>
        /// Gracefully closes the connection and it's resources.
        /// </summary>
        public void Finish()
        {
            TryClear();
            if (client != null)
            {
                if (client.Client != null)
                {
                    if (client.Client.Connected)
                    {
                        client.Client.Shutdown(SocketShutdown.Both);
                        client.Client.Disconnect(true);
                    }
                    client.Client.Dispose();
                }
                client.Close();
                client.Dispose();
            }
            if (SecureStream != null)
            {
                SecureStream.Close();
                SecureStream.Dispose();
            }
        }

        /// <summary>
        /// Deletes all actions queued within this connection.
        /// </summary>
        /// <returns>Always returns TRUE</returns>
        public bool TryClear()
        {
            bool done = false;
            while (TryDequeue(out _))
                if (!done) done = true;
            return done;
        }

        /// <summary>
        /// Handles elapsing of timeout timer, which leads to connection closing.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void TimeOutElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //timeOut.Stop();
            //timeOut.Dispose();
            TimeOut.Interval = 1000;
            TryClear();
            //Finish();
            Enqueue(new WWAction(ActionType.Close, true));
        }

        #endregion

    }    
}
