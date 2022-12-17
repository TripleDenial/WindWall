using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using WWVizirLib.DataStructures;

namespace WWVizirLib
{
    public static class VizirRequest
    {
        // get methods
        public static bool Ping(WWRestConnector _rc)
        {
            try
            {
                string uri = "/vizir/v1/api/Auth/Ping";
                _rc.RequestGet(uri, ResponseType.String);
                return true;
            }
            catch(Exception ex)
            {
                ex.Source = ex.Source;
                return false;
            }            
        }
        public static PropertyTemplate GetTemplateById(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/PropertyTemplate/GetItemByKey?key=" + _id.ToString();
            return _rc.RequestGet(uri, ResponseType.Json, typeof(PropertyTemplate)) as PropertyTemplate;
        }
        public static PropertyTemplate DeleteTemplate(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/PropertyTemplate/DeleteItem?key=" + _id.ToString();
            return _rc.RequestDelete(uri, ResponseType.Json, typeof(PropertyTemplate)) as PropertyTemplate;
        }
        public static CardCategory GetCategoryById(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/PersonCardCategory/GetItemByKey?key=" + _id.ToString();
            return _rc.RequestGet(uri, ResponseType.Json, typeof(CardCategory)) as CardCategory;
        }
        public static UserGroup GetUserGroupById(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/UserGroup/GetItemByKey?key=" + _id.ToString();            
            return _rc.RequestGet(uri, ResponseType.Json, typeof(UserGroup)) as UserGroup;            
        }
        public static bool ExistPersonCard(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/PersonCard/ExistItem?criteria.id=" + _id.ToString();
            return (bool)_rc.RequestGet(uri, ResponseType.Bool);
        }
        public static bool ExistPersonCard(WWRestConnector _rc, string _cardNumber)
        {
            string uri = "/vizir/v1/api/PersonCard/ExistItem?criteria.information=" + _cardNumber;
            return (bool)_rc.RequestGet(uri, ResponseType.Bool);            
        }
        public static PersonCard GetPersonCard(WWRestConnector _rc, int _id, bool includeAllData = false)
        {
            string uri = "/vizir/v1/api/PersonCard/GetItem?criteria.id=" + _id.ToString();
            if (includeAllData) uri += "&criteria.includePersonCardPropertyValues=true"
                + "&criteria.includeFiles=true"
                + "&criteria.includeFileMetadatas=true"
                + "&criteria.includePersonCardCategory=true"
                + "&criteria.includeUserGroup=true"
                + "&criteria.includeFaceCard=true"
                + "&criteria.includefacecardPhotoSample=true";
            return _rc.RequestGet(uri, ResponseType.Json, typeof(PersonCard)) as PersonCard;            
        }
        public static PersonCard GetPersonCard(WWRestConnector _rc, string _cardNumber, bool includeAllData = false)
        {
            string uri = "/vizir/v1/api/PersonCard/GetItem?criteria.informationPart=" + _cardNumber;
            return _rc.RequestGet(uri, ResponseType.Json, typeof(PersonCard)) as PersonCard;
        }
        public static PersonCard DeletePersonCard(WWRestConnector _rc, int _id)
        {
            string uri = "/vizir/v1/api/PersonCard/DeleteItem?key=" + _id.ToString();
            return _rc.RequestDelete(uri, ResponseType.Json, typeof(PersonCard)) as PersonCard;
        }

        // support methods
        public static UserInfo Login(WWRestConnector _rc, HostStub _hostStub)
        {
            using (StringContent loginContent = WWRestConnector.SerializeJson(_hostStub))
            {
                string uri = "/vizir/v1/api/Auth/Login";
                return _rc.RequestPost(uri, loginContent, ResponseType.Json, typeof(UserInfo)) as UserInfo;                  
            }                            
        }
        public static List<PhotoInfo> BioEnroll(WWRestConnector _rc, byte[] _photo)
        {
            using (ByteArrayContent photoContent = new ByteArrayContent(_photo))
            {
                string uri = "/vizir/v1/api/Bio/Enroll";
                return _rc.RequestPost(uri, photoContent, ResponseType.Json, typeof(List<PhotoInfo>)) as List<PhotoInfo>;
            }            
        }
        public static PersonCard SavePersonCard(WWRestConnector _rc, string _cardNumber, int _templateId, int _categoryId, int _usergroupId, FileInfo _photoFile)
        {
            byte[] photoBytes = File.ReadAllBytes(_photoFile.FullName);
            return SavePersonCard(_rc,_cardNumber,_templateId, _categoryId,_usergroupId, photoBytes, _photoFile.Name);              
        }
        public static PersonCard SavePersonCard(WWRestConnector _rc, string _cardNumber, int _templateId, int _categoryId, int _usergroupId, byte[] _photoBytes, string _fileName)
        {
            List<PhotoInfo> photoInfo = BioEnroll(_rc, _photoBytes);
            if (photoInfo.Count == 0) throw new Exception("There is no face detected in the image!");
            PropertyTemplate template = GetTemplateById(_rc, _templateId);
            List<PropertyTemplateEntryValue> templateValues = FillPersonCardTemplate(template, _cardNumber);
            CardCategory category = GetCategoryById(_rc, _categoryId);
            UserGroup usergroup = GetUserGroupById(_rc, _usergroupId);
            PersonCard personCard = new PersonCard()
            {
                AlternateId = VizirHash.GenerateAlternateId(_cardNumber + DateTime.Now.ToLongTimeString()),
                IsDeleted = false,
                IsActive = true,
                Information = _cardNumber,
                ActivePropertyTemplateId = _templateId,
                PersonCardPropertyValues = templateValues,
                FileMetadatas = new List<FileMetadata>()
                {
                    new FileMetadata(photoInfo[0],_fileName,_photoBytes)
                },
                PersonCardCategoryId = _categoryId,
                PersonCardCategory = category,
                UserGroupId = _usergroupId,
                UserGroup = usergroup,
                CommonQuality = 1,
                CreatedBy = _rc.Username,
                Created = DateTime.Now,
                Modified = DateTime.Now
            };

            using (MultipartContent content = GeneratePersonCardMultipart(personCard, _photoBytes))
            {
                string uri = "/vizir/v1/api/PersonCard/SavePersonCard";
                return _rc.RequestPost(uri, content, ResponseType.Json, typeof(PersonCard)) as PersonCard;
            }
        }
        public static PersonCard EditPersonCardNumber(WWRestConnector _rc, int _id, string _cardNumber = "")
        {
            PersonCard personCard = GetPersonCard(_rc, _id);
            return EditPersonCardNumber(_rc, personCard, _cardNumber);
        }
        public static PersonCard EditPersonCardNumber(WWRestConnector _rc, PersonCard _personCard, string _cardNumber = "")
        {
            if(_cardNumber != "")
            {
                _personCard.Information = _cardNumber;
                _personCard.Modified = DateTime.Now;
                foreach (PropertyTemplateEntryValue val in _personCard.PersonCardPropertyValues)
                    if (val.PropertyTemplateEntry.Name == "PassId")
                        val.Value = _cardNumber;
                using (HttpContent cardContent = WWRestConnector.SerializeJson(_personCard))
                {
                    string uri = "/vizir/v1/api/PersonCard/SaveItem";
                    return _rc.RequestPost(uri, cardContent, ResponseType.Json, typeof(PersonCard)) as PersonCard;
                }
            }
            return _personCard;            
        }

        // support methods
        private static List<PropertyTemplateEntryValue> FillPersonCardTemplate(PropertyTemplate _template, string _cardNumber)
        {
            List<PropertyTemplateEntryValue> templateValues = new List<PropertyTemplateEntryValue>();
            foreach (PropertyTemplateEntry entry in _template.PropertyTemplateEntries)
            {
                PropertyTemplateEntryValue templateEntryValue = new PropertyTemplateEntryValue()
                {
                    PropertyTemplateEntryId = entry.Id,
                    PropertyTemplateEntry = entry,
                    IsNew = true,
                    Value = entry.Name == "PassId" ? _cardNumber : ""
                };
                templateValues.Add(templateEntryValue);
            }
            return templateValues;
        }
        private static MultipartContent GeneratePersonCardMultipart(PersonCard _personCard, byte[] _photoBytes)
        {
            string boundary = VizirHash.GenerateBoundary(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.sss"));
            MultipartContent content = new MultipartFormDataContent(boundary);
            StringContent contentJson = WWRestConnector.SerializeJson(_personCard);
            contentJson.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data");
            content.Add(contentJson);
            ByteArrayContent contentPhoto = new ByteArrayContent(_photoBytes, 0, _photoBytes.Length);
            contentPhoto.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data");
            content.Add(contentPhoto);
            return content;
        }
        
    }    
}
