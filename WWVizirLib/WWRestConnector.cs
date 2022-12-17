using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Json;
using System.IO;
using System.Text;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using WWVizirLib.DataStructures;
using System.Security.Cryptography;

namespace WWVizirLib
{
    public enum ResponseType { Json, String, Bytes, Bool } 

    public class WWRestConnector
    {
        public HttpClient Client  { get; } = new HttpClient();
        public string Host { get; set; }
        public ushort Port { get; set; }
        public string Username {
            get { return username; }
            set {
                Credentials = Convert.ToBase64String(Encoding.Default.GetBytes(Username + ":" + Password));
                username = value;
            }
        }
        public string Password {
            private get { return password; }
            set {
                Credentials = Convert.ToBase64String(Encoding.Default.GetBytes(username + ":" + password));
                password = value;
            }
        }
        public string Credentials { get; set; }

        private string username;
        private string password;

        /// <summary>
        /// Performs serialization of an object into JSON string according to DataContracts.
        /// </summary>
        /// <param name="content">Object to serailize.</param>
        /// <returns>StringContent instance containing JSON of the object that can be used for HTTP requests.</returns>
        public static StringContent SerializeJson(object content)
        {
            if (content == null) return null;
            StringContent result;
            DataContractJsonSerializer ser = new DataContractJsonSerializer(content.GetType());
            using (MemoryStream ms = new MemoryStream())
            {
                ser.WriteObject(ms, content);
                ms.Position = 0;
                using (StreamReader sr = new StreamReader(ms))
                {
                    result = new StringContent(sr.ReadToEnd(), Encoding.UTF8, "application/json");
                }                    
            }
            return result;
        }
        public static object DeserializeJson(HttpContent jsonContent, Type t, Encoding enc = null)
        {
            if (enc == null) enc = Encoding.UTF8;
            using (var contentStream = jsonContent.ReadAsStreamAsync().Result)
            {
                using (StreamReader sr = new StreamReader(contentStream))
                {
                    using (Stream jsonStream = new StringContent(sr.ReadToEnd(), enc).ReadAsStreamAsync().Result)
                    {
                        DataContractJsonSerializer ser = new DataContractJsonSerializer(t);                        
                        return ser.ReadObject(jsonStream);
                    }                        
                }
            }
        }
        public static string ContentToString(HttpContent content, Encoding enc = null)
        {
            if (enc == null) enc = Encoding.UTF8;
            using (var contentStream = content.ReadAsStreamAsync().Result)
            {
                using (StreamReader sr = new StreamReader(contentStream))
                {
                    return new StringContent(sr.ReadToEnd(), enc).ReadAsStringAsync().Result;
                }
            }
        }

        public WWRestConnector(string _host, ushort _port)
        {
            Host = _host;
            Port = _port;
            Client.Timeout = new TimeSpan(0, 0, 0, 5);
            Password = "";
            Credentials = "";
            Username = "";
        }

        private void SetRequestHeader(ResponseType _responseType)
        {
            Client.DefaultRequestHeaders.Clear();
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Credentials);
            Client.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("utf-8"));
            if (_responseType == ResponseType.Json)
                Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }
        public object RequestGet(string _request, ResponseType _responseType = ResponseType.String, Type _jsonType = null)
        {
            SetRequestHeader(_responseType);
            using (HttpResponseMessage response = Client.GetAsync("http://" + Host + ":" + Port + _request).Result)
            {
                if (!response.IsSuccessStatusCode) throw new Exception("Error: " + response.ReasonPhrase + "\r\n" + response.Content.ReadAsStringAsync().Result);
                switch (_responseType)
                {
                    case ResponseType.String: return response.Content.ReadAsStringAsync().Result;
                    case ResponseType.Bool: return bool.Parse(response.Content.ReadAsStringAsync().Result);
                    case ResponseType.Bytes: return response.Content.ReadAsByteArrayAsync().Result;
                    case ResponseType.Json: return DeserializeJson(response.Content, _jsonType);
                    default: throw new Exception("Unknown response type!");
                }                
            }
        }
        public object RequestDelete(string _request, ResponseType _responseType = ResponseType.String, Type _jsonType = null)
        {
            SetRequestHeader(_responseType);
            using (HttpResponseMessage response = Client.DeleteAsync("http://" + Host + ":" + Port + _request).Result)
            {
                if (!response.IsSuccessStatusCode) throw new Exception("Error: " + response.ReasonPhrase + "\r\n" + response.Content.ReadAsStringAsync().Result);
                switch (_responseType)
                {
                    case ResponseType.String: return response.Content.ReadAsStringAsync().Result;
                    case ResponseType.Bool: return bool.Parse(response.Content.ReadAsStringAsync().Result);
                    case ResponseType.Bytes: return response.Content.ReadAsByteArrayAsync().Result;
                    case ResponseType.Json: return DeserializeJson(response.Content, _jsonType);
                    default: throw new Exception("Unknown response type!");
                }
            }
        }
        public object RequestPost(string _request, HttpContent _content, ResponseType _responseType = ResponseType.String, Type _jsonType = null)
        {
            SetRequestHeader(_responseType);
            using (HttpResponseMessage response = Client.PostAsync("http://" + Host + ":" + Port + _request,_content).Result)
            {
                if (!response.IsSuccessStatusCode) throw new Exception("Error: " + response.ReasonPhrase + "\r\n" + response.Content.ReadAsStringAsync().Result);
                switch (_responseType)
                {
                    case ResponseType.String: return response.Content.ReadAsStringAsync().Result;
                    case ResponseType.Bool: return bool.Parse(response.Content.ReadAsStringAsync().Result);
                    case ResponseType.Bytes: return response.Content.ReadAsByteArrayAsync().Result;
                    case ResponseType.Json: return DeserializeJson(response.Content, _jsonType);
                    default: throw new Exception("Unknown response type!");
                }
            }
        }

    }
}
