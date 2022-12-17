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
    public class HostStub
    {
        [DataMember(Name = "Host")]
        public string Host { get; set; }
    }
}
