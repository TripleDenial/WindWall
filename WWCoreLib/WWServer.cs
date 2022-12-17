using System;
using System.Collections.Generic;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using WWCoreLib.HardwareAccessController;

namespace WWCoreLib
{
    public class WWServer : WWInteractor
    {
        #region ServerScope
        
        protected List<WWConnection> connections;
        protected X509Certificate cert;        
        protected ObservableTcpServer listener = null;

        /// <summary>
        /// Timeout in milliseconds defines in what time inactive connection will be dropped.
        /// </summary>
        public int ConnectionTimeout { get { return timeout; } }

        /// <summary>
        /// Server wrapper
        /// </summary>
        public ObservableTcpServer Server { get { return listener; } }

        /// <summary>
        /// Gets colletion of WWConnection objects that server is operating with.
        /// </summary>
        public List<WWConnection> Connections
        {
            get { return mode == InteractionMode.Server ? connections : null; }
        }
        
        /// <summary>
        /// Creates an instance of WWServer class with certain poll period.
        /// </summary>
        /// <param name="verbose_auth">Set true if you want to get information about encryption and authentication.</param>
        /// <param name="p">Period of checking connection state in milliseconds.</param>
        /// <param name="u">Type of interaction unit, which defines server operation mode.</param>
        /// <param name="p">Poll period in milliseconds defines how often connection state is checked.</param>
        /// <param name="t">Timeout in milliseconds defines in what time inactive connection will be dropped.</param>
        public WWServer(bool verbose_auth,InteractionUnit u,int p = 100, int t = 10000) : base(InteractionMode.Server,u,verbose_auth,p,t)
        {
            connections = new List<WWConnection>();
        }

        /// <summary>
        /// Makes server to start accepting incomming connections on certain TCP port.
        /// </summary>
        /// <param name="certPath">Path to server certificate file used to maintain secure connection.</param>
        /// <param name="port">TCP port that server should listen.</param>
        public void Start(string certPath, int port)
        {
            try
            {
                cert = X509Certificate.CreateFromCertFile(certPath);
                listener = new ObservableTcpServer(IPAddress.Any, port);    // Create a TCP/IP (IPv4) socket and listen for incoming connections.
                listener.Start();                
                Info?.Invoke(null,"Server started on port "+port.ToString()+" successfully!");
                listener.BeginAcceptTcpClient(AcceptConnection, listener); //enable incomming connections
            }
            catch (Exception ex)
            {
                Info?.Invoke(null,ex.Message);                
            }
        }

        /// <summary>
        /// Makes server to start accepting incomming connections on certain TCP port.
        /// </summary>
        /// <param name="cert2">Server certificate used to maintain secure connection.</param>
        /// <param name="port">TCP port that server should listen.</param>
        public void Start(X509Certificate2 cert2, int port)
        {
            try
            {
                cert = cert2;
                listener = new ObservableTcpServer(IPAddress.Any, port);    // Create a TCP/IP (IPv4) socket and listen for incoming connections.
                listener.Start();
                Info?.Invoke(null, "Server started on port " + port.ToString() + " successfully!");
                listener.BeginAcceptTcpClient(AcceptConnection, listener); //enable incomming connections
            }
            catch (Exception ex)
            {
                Info?.Invoke(null, ex.Message);                
            }
        }

        /// <summary>
        /// Initiates closing connections of all clients currently connected. Server no longer accepts connections.
        /// </summary>
        public void Stop()
        {
            try
            {
                if (listener.IsActive)
                    listener.Stop();
                Info?.Invoke(null,"Server stopped! All clients disconnected.");
            }
            catch (Exception ex)
            {
                Info?.Invoke(null,ex.Message);                
            }
        }

        #endregion

        #region ConnectionScope

        /// <summary>
        /// Accepts and processes TcpClient connection in the separated thread up to connection closing.
        /// </summary>
        /// <param name="result">TcpListener used to accept connections.</param>
        protected virtual void AcceptConnection(IAsyncResult result)
        {
            try
            {
                if (!listener.IsActive) return;
                listener.BeginAcceptTcpClient(AcceptConnection, listener);
                using (TcpClient client = listener.EndAcceptTcpClient(result))
                {
                    WWConnection con = new WWConnection(client, timeout);
                    using (con.SecureStream = new SslStream(client.GetStream(), false))
                    {
                        con.SecureStream.AuthenticateAsServer(cert, false, SslProtocols.Tls12, false);    //server authentication
                        con.SecureStream.ReadTimeout = 5000;
                        con.WorkThread = Thread.CurrentThread;
                        if (verboseAuth) Info?.Invoke(con,SSLConnectionInfo(con.SecureStream));
                        Info?.Invoke(con,"Client " + con.Remote + " connected!");
                        connections.Add(con);
                        OnConnect?.Invoke(con);
                        con.TimeOut.Start();
                        while (con.Client.Connected)
                        {
                            try
                            {
                                if (listener.IsActive) CheckConnection(con);
                                else con.Enqueue(new WWAction(ActionType.Close, true));
                                if (con.Count == 0) Thread.Sleep(period);
                                else DoNextAction(con);
                            }
                            catch(Exception ex)
                            {
                                Info?.Invoke(null, "Exception: " + ex.Message + "\r\n" + ex.StackTrace);
                            }                            
                        }
                        FinalizeConnection(con);
                    }
                }                
            }
            catch (AuthenticationException e)
            {
                Info?.Invoke(null,"Exception: " + e.Message + "\r\n" + e.StackTrace);
                if (e.InnerException != null)
                    Info?.Invoke(null,"Inner exception: " + e.InnerException.Message + "\r\n" + e.StackTrace);
                Info?.Invoke(null,"Authentication failed - closing the connection.");                
            }
            catch (Exception ex)
            {
                Info?.Invoke(null,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);                
            }
        }

        /// <summary>
        /// Performs atomic operations with connection.
        /// </summary>
        protected virtual void DoNextAction(WWConnection con)
        {
            if (!con.TryDequeue(out WWAction cur_action))
                return;
            //WWAction cur_action = con.Dequeue();
            try
            {
                if (cur_action == null) return;
                switch (cur_action.Type)
                {
                    case ActionType.Read:           // perform read action
                        con.TimeOut.Stop();
                        con.TimeOut.Start();
                        con.IsReadInQueue = false;                       
                        object data = unit == InteractionUnit.Object ? con.PerformRead() : con.PerformReadBytes();
                        ReportFlow(con,data,true);
                        Output?.Invoke(con,data);
                        break;
                    case ActionType.Write:          // perforam wri-teaction
                        if (unit == InteractionUnit.Object) con.PerformWrite(cur_action.Item);
                        else
                        {
                            if(((byte[])cur_action.Item).Length > 1024) // make timeout longer for big data to write
                            {
                                con.TimeOut.Stop();
                                con.TimeOut.Interval = timeout * 12;
                                con.TimeOut.Start();
                            }                            
                            con.PerformWriteBytes((byte[])cur_action.Item);
                        }                        
                        ReportFlow(con, cur_action.Item, false);
                        break;
                    case ActionType.Close:          // initiate connection closing
                        FinalizeConnection(con);                        
                        if ((bool)cur_action.Item == true)
                            Info?.Invoke(con,"Client " + con.Remote + " disconnected!");                        
                        break;
                }
            }
            catch (Exception ex)
            {
                Info?.Invoke(con,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);                
            }
        }
        
        /// <summary>
        /// Initiates sending message to the number of clients, connected to server.
        /// </summary>
        /// <param name="msg">Message to be sent.</param>
        /// <param name="cons">Array of WWConnection that message should be sent to.</param>
        public override void Send(object data, params WWConnection[] cons)
        {
            foreach (WWConnection con in cons)
                if (con != null && connections.Contains(con))
                {
                    try
                    {
                        if (unit == InteractionUnit.Bytes)
                        {
                            if (data.GetType().Name == "Byte[]")                            
                                con.Enqueue(new WWAction(ActionType.Write, data));                            
                            else if (data.GetType().Name == "WWMessage")                            
                                con.Enqueue(new WWAction(ActionType.Write, ((WWMessage)data).ToBytes()));
                        }
                        else                        
                            con.Enqueue(new WWAction(ActionType.Write, data));                                            
                        Input?.Invoke(con, data);                        
                    }
                    catch (Exception ex)
                    {
                        Info?.Invoke(con,"Error: " + ex.Message + "\r\n" + ex.StackTrace);                        
                    }
                }
        }


        /// <summary>
        /// Gracefully finishes given connection, if it still exists.
        /// </summary>
        /// <param name="con">Connection to close.</param>
        private void FinalizeConnection(WWConnection con)
        {
            if (connections.Contains(con))
            {
                connections.Remove(con);
                OnDisconnect?.Invoke(con);
                con.Finish();
            }
        }

        #endregion
    }

    /// <summary>
    /// Server wrapping class to expose protected Active property.
    /// </summary>
    public class ObservableTcpServer : TcpListener
    {
        /// <summary>
        /// Standart constructor.
        /// </summary>
        /// <param name="endpoint">EndPoint object representing IP-address and port server is listening.</param>
        public ObservableTcpServer(IPEndPoint endpoint) : base(endpoint) { }

        /// <summary>
        /// Standart constructor.
        /// </summary>
        /// <param name="addr">String representing IP-address server is listening.</param>
        /// <param name="port">String representing port server is listening.</param>
        public ObservableTcpServer(IPAddress addr, int port) : base(addr, port) { }

        /// <summary>
        /// Returns TRUE if server is active and waiting for connections.
        /// </summary>
        public bool IsActive { get { return this.Active; } }
    }
}
