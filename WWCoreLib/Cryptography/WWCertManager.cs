using System;
using System.IO;
using System.Text;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Extension;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Prng;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Operators;

namespace WWCoreLib.Cryptography
{
    /// <summary>
    /// Class used to generate .X509 certificates, get and put them into store.
    /// </summary>
    public static class WWCertManager {
        #region Storing

        /// <summary>
        /// Searches certificate store for certificate with given thumbprint.
        /// </summary>
        /// <param name="store">Store to search.</param>
        /// <param name="location">Store location to search.</param>
        /// <param name="thumbprint">Thumbprint  of desired certificate.</param>
        /// <returns>.X509 certificate object.</returns>
        public static X509Certificate2 GetCertByThumbprint(int store, int location, string thumbprint)
        {
            using (X509Store certStore = new X509Store((StoreName)store, (StoreLocation)location))
            {
                certStore.Open(OpenFlags.ReadOnly);
                foreach (X509Certificate2 cert in certStore.Certificates)
                    if (cert.Thumbprint == thumbprint)
                        return cert;
                return null;
            }
        }

        /// <summary>
        /// Searches for active WindWall CA certificate.
        /// </summary>
        /// <returns>.X509 certificate object.</returns>
        public static X509Certificate2 GetCurrentCACert()
        {
            X509Certificate2 ca_cert = null;
            X509Store store = new X509Store(StoreName.Root, StoreLocation.LocalMachine);
            store.Open(OpenFlags.ReadOnly);
            foreach (X509Certificate2 cert in store.Certificates)
                if ((cert.Issuer == cert.Subject) && cert.Subject.Contains("WindWall Certification Authority"))
                {
                    ca_cert = cert;
                    break;
                }
            store.Close();
            store.Dispose();
            return ca_cert;
        }

        /// <summary>
        /// Store certificate into certain store and location.
        /// </summary>
        /// <param name="cert">.X509 certificate to store.</param>
        /// <param name="storeName">Store whene certificate should be put.</param>
        /// <param name="storeLocation">Store location where certificate should be put.</param>
        public static void StoreCert(X509Certificate2 cert, StoreName storeName, StoreLocation storeLocation)
        {
            X509Store store = new X509Store(storeName, storeLocation);
            store.Open(OpenFlags.ReadWrite);
            store.Add(cert);
            store.Close();
            store.Dispose();
        }

        /// <summary>
        /// Store certificate info trusted root store on local machine.
        /// </summary>
        /// <param name="filepath">Path to file containing .X509 CA certificate.</param>
        public static void StoreCACert(string filepath) {
            using (X509Certificate2 cert = Deserialize(File.ReadAllBytes(filepath))) {
                StoreCert(cert, StoreName.Root, StoreLocation.LocalMachine);
            }
        }

        /// <summary>
        /// Store certificate into user location of my store.
        /// </summary>
        /// <param name="cert">.X509 certificate to store.</param>
        /// <param name="subject">Name of subject of certificate to check if it already exists.</param>
        public static void StoreUserCert(X509Certificate2 cert, string subject = "") {
            if (!string.IsNullOrEmpty(subject)) RemoveCert("WindWall Certification Authority", subject, StoreName.My, StoreLocation.CurrentUser);
            StoreCert(cert, StoreName.My, StoreLocation.CurrentUser);
        }

        /// <summary>
        /// Removes certificate by it's thumbprint from the store.
        /// </summary>
        /// <param name="thumbprint">Certificate thumbprint to search for.</param>
        /// <param name="storeName">Store to search.</param>
        /// <param name="storeLocation">Store location to search.</param>
        public static void RemoveCert(string thumbprint, StoreName storeName, StoreLocation storeLocation)
        {
            using (X509Store store = new X509Store(storeName, storeLocation))
            {
                store.Open(OpenFlags.ReadWrite);
                foreach (X509Certificate2 cert in store.Certificates)
                    if (cert.Thumbprint == thumbprint)
                    {
                        store.Remove(cert);
                        break;
                    }
            }
        }

        /// <summary>
        /// Removes certificate by it's issuer and subject strings from the store.
        /// </summary>
        /// <param name="issuer">Certificate issuer to search for.</param>
        /// <param name="subject">Certificate subject to search for.</param>
        /// <param name="storeName">Store to search.</param>
        /// <param name="storeLocation">Store location to search.</param>
        public static void RemoveCert(string issuer, string subject, StoreName storeName, StoreLocation storeLocation)
        {
            using (X509Store store = new X509Store(storeName, storeLocation))
            {
                store.Open(OpenFlags.ReadWrite);
                foreach (X509Certificate2 cert in store.Certificates)
                    if (cert.Issuer == "CN=" + issuer && cert.Subject == "CN=" + subject)
                    {
                        store.Remove(cert);
                        break;
                    }
            }
        }

        #endregion

        #region Generating       

        /// <summary>
        /// Generates server certificate signed by active WindWall CA and serializes it.
        /// </summary>
        /// <param name="subject">Subject to generate certificate for.</param>
        /// <param name="pemPrivateBytes">Private key bytes.</param>
        /// <returns>.X509 certificate bytes (.crt file)</returns>
        public static byte[] GenerateServerCertFile(string subject, out byte[] pemPrivateBytes)
        {
            X509Certificate2 caCert = GetCurrentCACert();
            using (X509Certificate2 serverCert = GenerateSignedCert(caCert, subject, out string pemPrivate)) {
                using (SecureString secStr = new SecureString()) {
                    secStr.AppendChar('W');
                    secStr.AppendChar('i');
                    secStr.AppendChar('n');
                    secStr.AppendChar('d');
                    secStr.AppendChar('W');
                    secStr.AppendChar('a');
                    secStr.AppendChar('l');
                    secStr.AppendChar('l');
                    //File.WriteAllBytes("c:\\ARMCERT", serverCert.Export(X509ContentType.Pkcs12,secStr));
                    pemPrivateBytes = Encoding.UTF8.GetBytes(pemPrivate);
                    return Serialize(serverCert);
                }
            }
        }

        /// <summary>
        /// Generates certificate signed by provided CA certificate.
        /// </summary>
        /// <param name="caCert">.X509 certificate of CA to sign with.</param>
        /// <param name="commonName">Subject to generate vertificate for.</param>
        /// <param name="pemPrivate">Pricate key string.</param>
        /// <param name="client">Set TRUE if certificate is for client, and set FALSE for server.</param>
        /// <returns>.X509 certificate object.</returns>
        public static X509Certificate2 GenerateSignedCert(X509Certificate2 caCert, string commonName, out string pemPrivate, bool client = false)
        {
            if (caCert == null) throw new ArgumentNullException(nameof(caCert), "CA certificate provided is null!");
            AsymmetricCipherKeyPair caKeys = DotNetUtilities.GetKeyPair(caCert.PrivateKey);
            CryptoApiRandomGenerator randomGenerator = new CryptoApiRandomGenerator();
            SecureRandom random = new SecureRandom(randomGenerator);
            ISignatureFactory signatureFactory = new Asn1SignatureFactory("SHA512WITHRSA", caKeys.Private, random);

            RsaKeyPairGenerator kpGenerator = new RsaKeyPairGenerator();
            kpGenerator.Init(new KeyGenerationParameters(new SecureRandom(), 2048));
            AsymmetricCipherKeyPair kp = kpGenerator.GenerateKeyPair();

            X509V3CertificateGenerator cGenerator = new X509V3CertificateGenerator();
            cGenerator.SetSerialNumber(BigInteger.ProbablePrime(120, new Random()));
            cGenerator.SetSubjectDN(new X509Name("CN=" + commonName));
            cGenerator.SetIssuerDN(new X509Name(caCert.Subject));
            cGenerator.SetNotBefore(DateTime.Now.AddMinutes(-240));
            cGenerator.SetNotAfter(DateTime.Now.Add(new TimeSpan(client ? 2 : 365, 0, 0, 0))); // Expire in 1 year            
            cGenerator.SetPublicKey(caKeys.Public); // Only the public key should be used here!

            cGenerator.AddExtension(X509Extensions.AuthorityKeyIdentifier, false, new AuthorityKeyIdentifierStructure(caKeys.Public));
            cGenerator.AddExtension(X509Extensions.SubjectKeyIdentifier, false, new SubjectKeyIdentifierStructure(kp.Public));
            if (client) cGenerator.AddExtension(X509Extensions.KeyUsage, false, new KeyUsage(KeyUsage.DigitalSignature + KeyUsage.KeyEncipherment + KeyUsage.DataEncipherment));
            else cGenerator.AddExtension(X509Extensions.KeyUsage, false, new KeyUsage(KeyUsage.DigitalSignature + KeyUsage.KeyEncipherment + KeyUsage.NonRepudiation));
            cGenerator.AddExtension(X509Extensions.BasicConstraints, true, new BasicConstraints(false));

            Org.BouncyCastle.X509.X509Certificate cert = cGenerator.Generate(signatureFactory); // Create a self-signed cert


            PrivateKeyInfo info = PrivateKeyInfoFactory.CreatePrivateKeyInfo(caKeys.Private);
            //info.ParsePrivateKey().GetEncoded()
            Asn1Sequence seq = (Asn1Sequence)Asn1Object.FromByteArray(info.ParsePrivateKey().GetDerEncoded());
            if (seq.Count != 9) throw new Exception("Malformed sequence in RSA private key");
            RsaPrivateKeyStructure rsa = RsaPrivateKeyStructure.GetInstance(seq);
            RsaPrivateCrtKeyParameters rsaparams = new RsaPrivateCrtKeyParameters(
                rsa.Modulus, rsa.PublicExponent, rsa.PrivateExponent, rsa.Prime1, rsa.Prime2, rsa.Exponent1, rsa.Exponent2, rsa.Coefficient);

            X509Certificate2 x509 = new X509Certificate2(cert.GetEncoded())
            {
                FriendlyName = "MAELSTROM",
                PrivateKey = DotNetUtilities.ToRSA(rsaparams)
            };//,"12345678",X509KeyStorageFlags.Exportable);
            pemPrivate = ExportPrivateKey(x509.PrivateKey as RSACryptoServiceProvider);
            //ca.PrivateKey

            return x509;
        }

        /// <summary>
        /// Exports private certificate key into string.
        /// </summary>
        /// <param name="csp">Provider containing crypto context</param>
        /// <returns>String representing pricvate key.</returns>
        public static string ExportPrivateKey(RSACryptoServiceProvider csp) {
            if (csp == null) throw new ArgumentNullException(nameof(csp), "Crypto provider is null!");            
            if (csp.PublicOnly) throw new ArgumentException("CSP does not contain a private key", nameof(csp));

            char[] base64 = null;
            var parameters = csp.ExportParameters(true);
            using (var stream = new MemoryStream()) {
                using (var innerStream = new MemoryStream()) {
                    using (var innerWriter = new BinaryWriter(innerStream)) {
                        EncodeIntegerBigEndian(innerWriter, new byte[] { 0x00 }); // Version
                        EncodeIntegerBigEndian(innerWriter, parameters.Modulus);
                        EncodeIntegerBigEndian(innerWriter, parameters.Exponent);
                        EncodeIntegerBigEndian(innerWriter, parameters.D);
                        EncodeIntegerBigEndian(innerWriter, parameters.P);
                        EncodeIntegerBigEndian(innerWriter, parameters.Q);
                        EncodeIntegerBigEndian(innerWriter, parameters.DP);
                        EncodeIntegerBigEndian(innerWriter, parameters.DQ);
                        EncodeIntegerBigEndian(innerWriter, parameters.InverseQ);
                        var length = (int)innerStream.Length;
                        using (var writer = new BinaryWriter(stream)) {
                            writer.Write((byte)0x30); // SEQUENCE
                            EncodeLength(writer, length);
                            writer.Write(innerStream.GetBuffer(), 0, length);
                            base64 = Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length).ToCharArray();
                        }
                    }                    
                }               
            }

            using (StringWriter outputStream = new StringWriter()) {
                // WriteLine terminates with \r\n, we want only \n
                outputStream.Write("-----BEGIN RSA PRIVATE KEY-----\n");
                // Output as Base64 with lines chopped at 64 characters
                for (var i = 0; i < base64.Length; i += 64) {
                    outputStream.Write(base64, i, Math.Min(64, base64.Length - i));
                    outputStream.Write("\n");
                }
                outputStream.Write("-----END RSA PRIVATE KEY-----");
                return outputStream.ToString();
            }
        }

        /// <summary>
        /// Encodes length into stream.
        /// </summary>
        /// <param name="stream">BinaryStream to put encoded length into.</param>
        /// <param name="length">Length value.</param>
        private static void EncodeLength(BinaryWriter stream, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length), "Length must be non-negative");
            if (length < 0x80)
            {
                // Short form
                stream.Write((byte)length);
            }
            else
            {
                // Long form
                var temp = length;
                var bytesRequired = 0;
                while (temp > 0)
                {
                    temp >>= 8;
                    bytesRequired++;
                }
                stream.Write((byte)(bytesRequired | 0x80));
                for (var i = bytesRequired - 1; i >= 0; i--)
                {
                    stream.Write((byte)(length >> (8 * i) & 0xff));
                }
            }
        }

        /// <summary>
        /// Encode bytes to BigEndian integer and put them into stream.
        /// </summary>
        /// <param name="stream">BinaryStream to put bytes into.</param>
        /// <param name="value">Byte array to encode.</param>
        /// <param name="forceUnsigned">Force integers to be unsigned.</param>
        private static void EncodeIntegerBigEndian(BinaryWriter stream, byte[] value, bool forceUnsigned = true)
        {
            stream.Write((byte)0x02); // INTEGER
            var prefixZeros = 0;
            for (var i = 0; i < value.Length; i++)
            {
                if (value[i] != 0) break;
                prefixZeros++;
            }
            if (value.Length - prefixZeros == 0)
            {
                EncodeLength(stream, 1);
                stream.Write((byte)0);
            }
            else
            {
                if (forceUnsigned && value[prefixZeros] > 0x7f)
                {
                    // Add a prefix zero to force unsigned if the MSB is 1
                    EncodeLength(stream, value.Length - prefixZeros + 1);
                    stream.Write((byte)0);
                }
                else
                {
                    EncodeLength(stream, value.Length - prefixZeros);
                }
                for (var i = prefixZeros; i < value.Length; i++)
                {
                    stream.Write(value[i]);
                }
            }
        }

        #endregion

        #region Serialization

        /// <summary>
        /// Returns .crt file with the certificate within.
        /// </summary>
        /// <param name="cert">Certificate to enclose.</param>
        /// <returns>File with certficate (.crt)</returns>
        public static byte[] Serialize(X509Certificate2 cert) {
            if (cert == null) return null;
            using (SecureString secStr = new SecureString()) {
                secStr.AppendChar('W');
                secStr.AppendChar('i');
                secStr.AppendChar('n');
                secStr.AppendChar('d');
                secStr.AppendChar('W');
                secStr.AppendChar('a');
                secStr.AppendChar('l');
                secStr.AppendChar('l');
                return cert.Export(X509ContentType.Cert);
            }            
        }

        /// <summary>
        /// Gets .X509 certificate object from byte array.
        /// </summary>
        /// <param name="bytes">Byte array (.crt file).</param>
        /// <returns>.X509 Certificate object.</returns>
        public static X509Certificate2 Deserialize(byte[] bytes)
        {
            using (SecureString secStr = new SecureString()) {
                secStr.AppendChar('W');
                secStr.AppendChar('i');
                secStr.AppendChar('n');
                secStr.AppendChar('d');
                secStr.AppendChar('W');
                secStr.AppendChar('a');
                secStr.AppendChar('l');
                secStr.AppendChar('l');
                X509Certificate2 cert2 = new X509Certificate2();
                cert2.Import(bytes, secStr, X509KeyStorageFlags.Exportable);
                return cert2;
            }
            // To mark it as exportable use the following constructor:
            // return new X509Certificate2(bytes, "SecurePassword", X509KeyStorageFlags.Exportable);
            // certToImport.HasPrivateKey must be true here!!
        }

        #endregion
        
    }
}
