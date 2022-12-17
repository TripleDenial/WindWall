using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace WWVizirLib.DataStructures
{
    [DataContract]
    public class PersonCard {
        [DataMember] public int Id { get; set; }
        [DataMember] public string AlternateId { get; set; }
        [DataMember] public bool IsDeleted { get; set; }
        [DataMember] public bool IsActive { get; set; }
        [DataMember] public string Information { get; set; }
        [DataMember] public int ActivePropertyTemplateId { get; set; }
        [DataMember] public List<PropertyTemplateEntryValue> PersonCardPropertyValues { get; set; }
        [DataMember] public List<FileMetadata> FileMetadatas { get; set; }
        [DataMember] public int PersonCardCategoryId { get; set; }
        [DataMember] public CardCategory PersonCardCategory { get; set; }
        [DataMember] public int UserGroupId { get; set; }
        [DataMember] public UserGroup UserGroup { get; set; }        
        [DataMember] public float CommonQuality { get; set; }
        [DataMember] public string CreatedBy { get; set; }
        [DataMember] public string DateCreated {
            get { return Created.ToString("yyyy-MM-ddTHH:mm:ss.sss000Z"); }
            set { Created = DateTime.Parse(value); }
        }
        [DataMember] public string DateModified {
            get { return Modified.ToString("yyyy-MM-ddTHH:mm:ss.sss000Z"); }
            set { Modified = DateTime.Parse(value); }
        }

        [IgnoreDataMember] public DateTime Created { get; set; }
        [IgnoreDataMember] public DateTime Modified { get; set; }

    }
}
