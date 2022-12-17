using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PropertyTemplate
    {
        [DataMember] public int Id { get; set; }

        [DataMember] public int UserGroupId { get; set; }

        [DataMember] public string Name { get; set; }

        [DataMember] public string TemplateString { get; set; }

        [DataMember] public List<PropertyTemplateEntry> PropertyTemplateEntries { get; set; }

        [DataMember] public bool IsDeleted { get; set; }

    }
}
