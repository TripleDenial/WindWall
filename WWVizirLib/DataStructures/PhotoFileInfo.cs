using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PhotoFileInfo
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string AlternateId { get; set; }
        [DataMember] public string SourceName { get; set; }
        [DataMember] public string Extension { get; set; }
        [DataMember] public string ContentType { get; set; }
        [DataMember] public string Md5Hash { get; set; }

        public PhotoFileInfo()
        {
        }

        public PhotoFileInfo(FileInfo _fi, byte[] _photoBytes)
        {
            AlternateId = VizirHash.GenerateAlternateId(_photoBytes);
            SourceName = _fi.Name;
            Extension = _fi.Extension;
            ContentType = "image/" + Extension.Replace(".", "");
            Md5Hash = VizirHash.GetMD5String(_photoBytes);
        }

        public PhotoFileInfo(string _fileName, byte[] _photoBytes)
        {
            AlternateId = VizirHash.GenerateAlternateId(_photoBytes);
            SourceName = _fileName;
            Extension = _fileName.IndexOf('.') > -1 ? _fileName.Substring(_fileName.LastIndexOf('.')) : _fileName;
            ContentType = "image/" + Extension.Replace(".", "");
            Md5Hash = VizirHash.GetMD5String(_photoBytes);
        }
    }
}
