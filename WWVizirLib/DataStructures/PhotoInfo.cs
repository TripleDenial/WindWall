using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PhotoInfo
    {
        [DataMember] public int Id { get; set; }
        [DataMember] public string AlternateId { get; set; }
        [DataMember] public int Class { get; set; }
        [DataMember] public ModelSample ModelSample { get; set; }
        [DataMember] public PhotoSample PhotoSample { get; set; }
        [DataMember] public PhotoMetadata PhotoMetadata { get; set; }
        [DataMember] public string Timestamp { get; set; }
        [DataMember] public double Quality { get; set; }

        [IgnoreDataMember]
        public DateTime Created
        {
            get
            {
                string dt = Timestamp.Substring(0, Timestamp.IndexOf(".")) + "Z";
                return DateTime.ParseExact(dt, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            }
        }

    }
}
