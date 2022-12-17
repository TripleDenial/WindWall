using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class FileMetadata
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string AlternateId { get; set; }
        [DataMember] public bool IsDeleted { get; set; }
        [DataMember] public PhotoFileInfo File { get; set; }
        [DataMember] public bool IsFacePattern { get; set; }
        [DataMember] public PhotoInfo FaceCard { get; set; }
        [DataMember] public bool IsTitle { get; set; }

        public FileMetadata()
        {   
        }
        public FileMetadata(PhotoInfo _photoInfo, string _fileName, byte[] _photoBytes)
        {
            AlternateId = VizirHash.GenerateAlternateId(_photoInfo.AlternateId);
            IsDeleted = false;
            IsFacePattern = true;
            IsTitle = false;
            File = new PhotoFileInfo(_fileName, _photoBytes);
            FaceCard = _photoInfo;
        }

    }
}
