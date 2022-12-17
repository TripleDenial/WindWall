using System;
using System.Threading;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

namespace WWCoreLib
{
    /// <summary>
    /// Class representing TLS client entity. Performs and maintains connection with TLS server, executing read and write actions.
    /// Supports authentication with or without client certificate.
    /// Provides disconnect timeout functionality.
    /// </summary>
    public class WWClient : WWInteractor
    {
        private WWConnection connection;

        /// <summary>
        /// Constructor gets the WWConnection client is using to operate.
        /// </summary>
        public WWConnection Connection
        {
            get { return mode == InteractionMode.Client ? connection : null; }
        }

        /// <summary>
        /// Creates an instance of WWClient class with certain poll period.
        /// </summary>
        /// <param name="verbose_auth">Set true if you want to get information about encryption and authentication.</param>
        /// <param name="p">Period of checking connection state in milliseconds.</param>
        public WWClient(bool verbose_auth,InteractionUnit u,int p = 100, int t = 10000) : base(InteractionMode.Client,u,verbose_auth,p,t)
        {           
        }
        
        /// <summary>
        /// Return true if given certificate is valid, otherwise - false.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="certificate"></param>
        /// <param name="chain"></param>
        /// <param name="sslPolicyErrors"></param>
        /// <returns>Returns true is certificate was accepted without errors. Otherwise - false.</returns>
        private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            //return true;
            if (sslPolicyErrors == SslPolicyErrors.None)
            {
                X509Certificate2 cert = new X509Certificate2(certificate);              
                chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;               
                return chain.Build(cert);
            }                                       
            return false;
        }

        /// <summary>
        /// Starts a thread processing secure connection to server.
        /// </summary>
        /// <param name="server">String representing IP address of DNS name of the server.</param>
        /// <param name="port">TCP port server is listening.</param>
        /// <param name="useCert">Set TRUE if client should provide sertificate to connect to server.</param>
        /// <returns>Returns false if WWClient already has active connection. Otherwise - true.</returns>
        public bool Connect(string server, int port, bool useCert = false)
        {
            if(connection == null || connection.Client == null || connection.Client.Connected == false)
            {
                connection = new WWConnection(1) { WorkThread = new Thread(ProcessConnection) };
                connection.WorkThread.Start(new object[] { server, port, useCert });
                return true;
            }
            return false;                        
        }
                
        /// <summary>
        /// Initiates client disconnection from server.
        /// </summary>
        /// <param name="verbose">Set TRUE if server should log the disconnection event.</param>
        public void Disconnect(bool verbose = true)
        {
            if (connection == null) return;
            connection.Enqueue(new WWAction(ActionType.Close, verbose));            
        }

        /// <summary>
        /// Creates, opens and performs data exchange using secure connection.
        /// </summary>
        private void ProcessConnection(object args)
        {
            string server = (string)((object[])args)[0];
            int port = (int)((object[])args)[1];
            bool useCert = (bool)((object[])args)[2];
            try
            {
                using (connection.Client = new TcpClient(server, port))                                     // create new outgoing connection
                {
                    //connection.Client.Client.LingerState = new LingerOption(true, 0);
                    using (connection.SecureStream = new SslStream(connection.Client.GetStream(), false,    // estabilish secured stream
                        new RemoteCertificateValidationCallback(ValidateServerCertificate), null))
                    {
                        if (AuthConnection(server,useCert))                                                 // authenticate
                        {
                            while (connection.Client != null && connection.Client.Connected)                // do actions until connection is closed
                            {
                                CheckConnection(connection);                                                
                                if (connection.Count == 0)
                                    Thread.Sleep(period);
                                else
                                    DoNextAction();
                            }
                        }
                        else
                            connection.Finish();
                    }
                }
            }
            catch(Exception ex)
            {
                WWLogger.LogThis(this, ex.Message, ex.StackTrace);
                //throw ex;
            }
                           
        }

        /// <summary>
        /// Performs authentication of the client using SSL.
        /// </summary>
        /// <param name="server">String representing IP address of DNS name of the server.</param>
        /// <param name="useCert">Set TRUE if client should provide sertificate to connect to server.</param>
        /// <returns>True if SSL authentication was successful. Otherwise - false.</returns>
        private bool AuthConnection(string server, bool useCert = false)
        {
            bool success = false;
            try
            {
                if(useCert)     // authenticate using client certficate 
                {
                    X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                    store.Open(OpenFlags.ReadOnly);
                    connection.SecureStream.AuthenticateAsClient(server, store.Certificates, SslProtocols.Tls12, false);
                    store.Close();
                    store.Dispose();
                }
                else            // authenticate without client certificate
                    connection.SecureStream.AuthenticateAsClient(server, null, SslProtocols.Tls12, false);
                if (verboseAuth) Info?.Invoke(connection,SSLConnectionInfo(connection.SecureStream));
                Info?.Invoke(connection,"Connected to server " + connection.Remote);
                OnConnect?.Invoke(connection);
                success = true;                
            }
            catch (AuthenticationException ex)
            {
                Info?.Invoke(connection,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);
                if (ex.InnerException != null)
                    Info?.Invoke(connection,ex.InnerException.Message + "\r\n" + ex.StackTrace);
                Info?.Invoke(connection,"Authentication failed - closing the connection.");
                if (connection != null && connection.Client != null)
                    connection.Client.Close();                
            }
            catch (Exception ex)
            {
                Info?.Invoke(connection,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);                
            }
            return success;
        }

        /// <summary>
        /// Performs atomic operations with connection.
        /// </summary>
        private void DoNextAction()
        {
            try
            {
                if (!connection.TryDequeue(out WWAction cur_action))
                    return;                
                switch (cur_action.Type)
                {
                    case ActionType.Read:   // read data from stream
                        connection.IsReadInQueue = false;
                        object data = unit == InteractionUnit.Object ? connection.PerformRead() : connection.PerformReadBytes();
                        ReportFlow(connection, data, true);
                        Output?.Invoke(connection,data);
                        break;
                    case ActionType.Write:  // write data to stream
                        if (unit == InteractionUnit.Object) connection.PerformWrite(cur_action.Item);
                        else connection.PerformWriteBytes((byte[])cur_action.Item);
                        ReportFlow(connection, cur_action.Item, false);
                        break;
                    case ActionType.Close:  // initiate connection closing                        
                        connection.Finish();
                        OnDisconnect?.Invoke(connection);                        
                        if ((bool)cur_action.Item == true)
                            Info?.Invoke(connection,"Disconnected from server " + connection.Remote + "!");
                        connection = null;
                        break;
                }
            }
            catch (Exception ex)
            {
                Info?.Invoke(connection,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }

        /// <summary>
        /// Sends data to the server over the secure connection.
        /// </summary>
        /// <param name="msg">String representing data to send.</param>
        /// <param name="cons">Parameter is not used in WWClient.</param>
        public override void Send(object data, params WWConnection[] cons)
        {
            try
            {
                if (connection != null && connection.Client != null)
                {
                    Input?.Invoke(connection,data);
                    connection.Enqueue(new WWAction(ActionType.Write, data));
                }
                    
            }
            catch (Exception ex)
            {
                Info?.Invoke(connection,"Exception: " + ex.Message + "\r\n" + ex.StackTrace);
            }
        }
    }
}
