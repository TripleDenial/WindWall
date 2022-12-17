using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace WWCoreLib
{
    /// <summary>
    /// Enumerates modes of interactor work.
    /// </summary>
    public enum InteractionMode { Server = 0, Client = 1 }

    /// <summary>
    /// Enumerates type of data units client or server exchange.
    /// </summary>
    public enum InteractionUnit { Bytes = 0, Object = 1 }
    
    /// <summary>
    /// Delegate used to output received data.
    /// </summary>
    /// <param name="con">WWConnection which is a source of data.</param>
    /// <param name="data">Received data.</param>
    public delegate void OutputDelegate(WWConnection con, object data);   

    /// <summary>
    /// Delegate used to inform about connection state.
    /// </summary>
    /// <param name="con">Associated WWConnection.</param>
    public delegate void ConnectDelegate(WWConnection con);

    /// <summary>
    /// Base class providing common functional for client-server interaction.
    /// Unifies connection state control, data output and exchange methods.
    /// </summary>
    public abstract class WWInteractor
    {
        #region FieldsAndProperties

        protected int period;
        protected int timeout;
        protected OutputDelegate Output;
        protected OutputDelegate Info;
        protected OutputDelegate Input;
        protected ConnectDelegate OnConnect;
        protected ConnectDelegate OnDisconnect;
        protected InteractionMode mode;
        protected InteractionUnit unit;
        protected bool verboseAuth;
        protected bool verboseFlow;                 
        
        /// <summary>
        /// Gets role this interactor is acting. 
        /// </summary>
        public InteractionMode Mode { get { return mode; } }

        /// <summary>
        /// Set TRUE to make server or client report sending or receiving data.
        /// </summary>
        public bool VerboseFlow { get { return verboseFlow; } set { verboseFlow = value; } }

        #endregion

        /// <summary>
        /// Create WWInteractor with certain role.
        /// </summary>
        /// <param name="m">Role according to which this interactor should operate.</param>
        /// <param name="verbose_auth">Set true if you want to get information about encryption and authentication.</param>
        /// <param name="p">Period of checking connection state in milliseconds.</param>
        public WWInteractor(InteractionMode m, InteractionUnit u, bool verbose_auth, int p, int t) 
        {
            period = p;
            timeout = t;
            mode = m;
            unit = u;
            verboseAuth = verbose_auth;
            verboseFlow = false;                   
        }

        /// <summary>
        /// Defines delegated methods providing access to WWConnection manipulation and data received over this connection.
        /// </summary>
        /// <param name="output_method">Method that processes string representing of data received.</param>
        /// <param name="info_method">Method that processes string representing service information about the connection.</param>       
        /// <param name="connect_method">Method that manipulates WWConnection information on connect.</param>
        /// <param name="disconnect_method">Method that manipulates WWConnection information on disconnect.</param>
        /// <param name="input_method">Method that processes string representing of data sent.</param>
        public void InitDelegation(OutputDelegate output_method, OutputDelegate info_method, ConnectDelegate connect_method, ConnectDelegate disconnect_method,OutputDelegate input_method)
        {
            Output = output_method;
            Info = info_method;
            Input = input_method;
            OnConnect = connect_method;
            OnDisconnect = disconnect_method;
        }

        /// <summary>
        /// Gets string describing certain SslStream, including encryption and ceritficate information.
        /// </summary>
        /// <param name="stream">SslStream that is described by string.</param>
        /// <returns>Secure connection information string.</returns>
        protected static string SSLConnectionInfo(SslStream stream)
        {
            //display connection properties
            StringBuilder sb = new StringBuilder();
            sb.Append("Cipher: " + stream.CipherAlgorithm + " strength " + stream.CipherStrength + ";\r\n");
            sb.Append("Hash: " + stream.HashAlgorithm + " strength " + stream.HashStrength + ";\r\n");
            sb.Append("Key exchange: " + stream.KeyExchangeAlgorithm + " strength " + stream.KeyExchangeStrength + ";\r\n");
            sb.Append("Protocol: " + stream.SslProtocol + ";\r\n");
            sb.Append("Is authenticated: " + stream.IsAuthenticated + " as server? " + stream.IsServer + ";\r\n");
            sb.Append("IsSigned: " + stream.IsSigned + ";\r\n");
            sb.Append("Is Encrypted: " + stream.IsEncrypted + ";\r\n");
            sb.Append("Can read: " + stream.CanRead + ", write " + stream.CanWrite + ";\r\n");
            sb.Append("Can timeout: " + stream.CanTimeout + ";\r\n");
            sb.Append("Certificate revocation list checked: " + stream.CheckCertRevocationStatus + ";\r\n");

            X509Certificate localCertificate = stream.LocalCertificate;
            if (stream.LocalCertificate != null)
                sb.Append("Local cert was issued to " + localCertificate.Subject
                    + " and is valid from " + localCertificate.GetEffectiveDateString()
                    + " until " + localCertificate.GetExpirationDateString() + ".");
            else
                sb.Append("Local certificate is null.");

            X509Certificate remoteCertificate = stream.RemoteCertificate;   // Display the properties of the client's certificate.
            if (stream.RemoteCertificate != null)
                sb.Append("\nRemote cert was issued to " + remoteCertificate.Subject
                    + " and is valid from " + remoteCertificate.GetEffectiveDateString()
                    + " until " + remoteCertificate.GetExpirationDateString() + ".");
            else
                sb.Append("Remote certificate is null.");

            return sb.ToString();
        }

        /// <summary>
        /// Checks if connection has data to receive or if it is closed, initiates appropriate actions.
        /// </summary>
        /// <param name="con">WWConnection to be checked.</param>
        protected void CheckConnection(WWConnection con)
        {
            if (con.Client.Available > 0 && !con.IsReadInQueue)
            {
                con.Enqueue(new WWAction(ActionType.Read));
                con.IsReadInQueue = true;               
            }
            if (!con.IsConnected)
            {
                con.Enqueue(new WWAction(ActionType.Close, true));                
            }
        }

        /// <summary>
        /// Initiates sending message through the number of connections.
        /// </summary>
        /// <param name="msg">Message to be sent.</param>
        /// <param name="cons">Array of WWConnection that message should be sent through.</param>        
        public abstract void Send(object data, params WWConnection[] cons);
        
        /// <summary>
        /// Informs using output method when data is sent or received.
        /// </summary>
        /// <param name="con">Associated connection.</param>
        /// <param name="data">Payload data.</param>
        /// <param name="receive">Set TRUE if data is received and FALSE if it is sent.</param>
        protected void ReportFlow(WWConnection con, object data, bool receive = false)
        {
            if(verboseFlow)
                Info?.Invoke(con, (receive ? "Received " : "Sent ")
                    + (unit == InteractionUnit.Object ? data.ToString() : "data")
                    + (receive ? " from " : " to ")
                    + (mode == InteractionMode.Server ? con.Remote : "server"));
        }
        
    }    
}
