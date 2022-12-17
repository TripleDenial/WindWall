using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WWVizirLib;
using WWVizirLib.DataStructures;

namespace WindWallTesting
{
    [TestClass]
    public class VizirRequests
    {
        [TestMethod] public void Ping()
        {
            WWRestConnector rc = InitConnector();      
            bool result = VizirRequest.Ping(rc);            
            Assert.AreEqual(result, true);
        }
        [TestMethod] public void Login()
        {
            WWRestConnector rc = InitConnector();
            HostStub hs = new HostStub { Host = "1" };

            UserInfo ui = VizirRequest.Login(rc,hs);            
            Assert.AreEqual(ui.Login,"admin");
        }
        [TestMethod] public void BioEnroll()
        {
            WWRestConnector rc = InitConnector();
            byte[] photo = File.ReadAllBytes("D:\\testphoto.jpg");

            List<PhotoInfo> result = VizirRequest.BioEnroll(rc, photo);
            Assert.AreNotEqual(result[0],null);
        }
        [TestMethod] public void GetTemplateByKey()
        {
            WWRestConnector rc = InitConnector();

            PropertyTemplate template = VizirRequest.GetTemplateById(rc, 2);
            Assert.AreNotEqual(template, null);
        }
        public void DeleteTemplate()
        {
            WWRestConnector rc = InitConnector();

            PropertyTemplate template = VizirRequest.DeleteTemplate(rc, 2);
            Assert.AreNotEqual(template, null);
        }
        [TestMethod] public void GetCategoryByKey()
        {
            WWRestConnector rc = InitConnector();

            CardCategory category = VizirRequest.GetCategoryById(rc, 1);
            Assert.AreNotEqual(category, null);
        }
        [TestMethod] public void GetUserGroupByKey()
        {
            WWRestConnector rc = InitConnector();

            UserGroup userGroup = VizirRequest.GetUserGroupById(rc, 2);
            Assert.AreNotEqual(userGroup, null);
        }
        [TestMethod] public void ExistPersonCard()
        {
            WWRestConnector rc = InitConnector();

            bool exist = VizirRequest.ExistPersonCard(rc, "12345");
            //Assert.AreNotEqual(userGroup, null);
        }
        [TestMethod] public void GetPersonCard()
        {
            WWRestConnector rc = InitConnector();

            PersonCard personCard = VizirRequest.GetPersonCard(rc, 17,true);
            Assert.AreNotEqual(personCard, null);
        }
        [TestMethod] public void DeletePersonCard()
        {
            WWRestConnector rc = InitConnector();

            PersonCard personCard = VizirRequest.DeletePersonCard(rc, 17);
            Assert.AreNotEqual(personCard, null);
        }
        [TestMethod] public void SavePersonCard()
        {
            WWRestConnector rc = InitConnector();

            byte[] photoBytes = File.ReadAllBytes("D:\\aurora2.jpg");
            PersonCard personCard = VizirRequest.SavePersonCard(rc, "1249363220187264", 4, 1, 2, photoBytes, "D:\\aurora2.jpg");
            Assert.AreNotEqual(personCard,null);
        }
        [TestMethod] public void EditPersonCardNumber()
        {
            WWRestConnector rc = InitConnector();

            PersonCard personCard = VizirRequest.EditPersonCardNumber(rc, 16,"5645645766");
            Assert.AreNotEqual(personCard, null);
        }


        private WWRestConnector InitConnector()
        {
            WWRestConnector rc = new WWRestConnector("172.16.248.151",34015)
            {
                Username = "admin",
                Password = "admin"
            };
            return rc;
        }
    }
    /*
    [TestClass]
    public class ConsoleAppTest
    {
        public TestContext context;
        public TestContext TestContext
        {
            get { return context; }
            set { context = value; }
        }

        [DataSource("Provider=SQLNCLI11;Data Source=ENGINE;Integrated Security=SSPI;Initial Catalog=Testing", "dbo.PolyndromeInput")]
        [TestMethod]
        public void TestRightWord()
        {
            string word = TestContext.DataRow["word"].ToString();
            bool result = Program.CheckPolyndrome(word);
            Assert.AreEqual(true, result, "Wrong result!");
        }

        [DataSource("Provider=SQLNCLI11;Data Source=ENGINE;Integrated Security=SSPI;Initial Catalog=Testing", "dbo.PolyndromeWrong")]
        [TestMethod]
        public void TestWrongWord()
        {
            string word = TestContext.DataRow["word"].ToString();
            bool result = Program.CheckPolyndrome(word);
            Assert.AreEqual(false, result, "Wrong result!");
        }

        [TestMethod]
        public void TestEmpty()
        {
            bool result = Program.CheckPolyndrome("");
            Assert.AreEqual(true, result, "Wrong result!");
        }       

    }*/
}
