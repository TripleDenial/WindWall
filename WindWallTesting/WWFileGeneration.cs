using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WWCoreLib;
using WWCoreLib.DataStructures;
using WWServiceLib;

namespace WindWallTesting
{
    [TestClass]
    public class WWFileGeneration
    {
        private const string MockedCardsAsBytes = "86EA973CD56204002000000022000000FF04E11000001E000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000400DFFD13000E0B14C0F0A5E9A91623000B000000100000000100000000000D000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000C00820014006B0814";

        private DataTable MockCardsTable() {
            DataTable dt = new DataTable();
            dt.Columns.Add("cardnumber", typeof(ulong));
            dt.Columns.Add("index_info", typeof(object));
            dt.Columns.Add("left", Type.GetType("System.Int32"));
            dt.Columns.Add("right", Type.GetType("System.Int32"));
            dt.Columns.Add("balance", Type.GetType("System.SByte"));
            dt.Columns.Add("pin",Type.GetType("System.UInt32"));
            dt.Columns.Add("disabled", Type.GetType("System.Boolean"));
            dt.Columns.Add("use_biometrics", Type.GetType("System.Boolean"));
            dt.Columns.Add("id", Type.GetType("System.Int32"));
            dt.Columns.Add("active_from", typeof(DateTime));
            dt.Columns.Add("active_to", Type.GetType("System.DateTime"));

            AvlTreeIndexInfo info1 = new AvlTreeIndexInfo(0, -1, 32, 34);
            dt.Rows.Add((ulong)1234567890987654, info1, 32, 34, -1, 4321, false, true, 111000, new DateTime(2020, 8, 23).AddDays(-5), new DateTime(2020, 8, 23).AddDays(5));
            AvlTreeIndexInfo info2 = new AvlTreeIndexInfo(0, 1, 11, 16);
            dt.Rows.Add((ulong)9876543210123456, info2, 11, 16, 1, DBNull.Value, true, false, 111001, new DateTime(2020, 8, 23).AddDays(-3), new DateTime(2020, 8, 23).AddDays(3));

            return dt;
        }

        private DataTable MockLevelsTable() {
            DataTable dt = new DataTable();
            dt.Columns.Add("level_id",Type.GetType("System.Int32"));
            dt.Columns.Add("id", Type.GetType("System.Int32"));
            dt.Columns.Add("level_on_hac", Type.GetType("System.Int16"));

            dt.Rows.Add(51, 110999, 1);
            dt.Rows.Add(52, 110999, 3);
            dt.Rows.Add(53, 111000, 2);
            dt.Rows.Add(54, 111001, 2);
            dt.Rows.Add(55, 111001, 3);

            return dt;
        }

        /*[TestMethod] public void GenerateMDFile()
        {
            int controllerId = 2;
            DateTime ts_md = DateTime.Now;
            ts_md = WWQuery.SetFileTimeStamp("MDfile");
            byte[] filedata = null;
            WWProcessor processor = new WWProcessor(new WWServer(true, InteractionUnit.Object),
                new WWServer(false, InteractionUnit.Bytes), new WWConnection(5000), new WWEvent());
            PrivateObject processorObject = new PrivateObject(processor);
            processorObject.Invoke("GenerateMDfile", controllerId, ts_md, filedata);
            
            //processor.GenerateMDfile(controllerId, ts_md, ref filedata);
        }*/

        [TestMethod] public void CardsDataTableToBytes() {
            DataTable cardsTable = MockCardsTable();
            DataTable levelsTable = MockLevelsTable();
            WWProcessor processor = new WWProcessor(null, null, null, new WWEvent());
            byte[] result;

            using (MemoryStream ms = new MemoryStream()) {
                //processor.PutCardsToBinaryStream(cardsTable, levelsTable, ms);
                result = ms.ToArray();
            }
            string resultAsString = WW.ToString(result);

            Assert.AreEqual(MockedCardsAsBytes.Length, resultAsString.Length);

            int diffPosition = -1;
            for (int i = 0; i < MockedCardsAsBytes.Length; i++) {
                if (MockedCardsAsBytes[i] != resultAsString[i]) {
                    diffPosition = i;
                    break;
                }
            }
            Assert.AreEqual(-1, diffPosition);
        }

        [TestMethod] public void CardsDataTableToBytes2() {
            DataTable cardsTable = MockCardsTable();
            DataTable levelsTable = MockLevelsTable();
            WWProcessor processor = new WWProcessor(null, null, null, new WWEvent());
            byte[] result;

            using (MemoryStream ms = new MemoryStream()) {
                //processor.PutCardsToBinaryStream(cardsTable, levelsTable, ms);
                result = ms.ToArray();
            }
            string resultAsString1 = WW.ToString(result);

            using (MemoryStream ms = new MemoryStream()) {
                //processor.PutCardsToBinaryStream2(cardsTable, levelsTable, ms);
                result = ms.ToArray();
            }
            string resultAsString2 = WW.ToString(result);

            Assert.AreEqual(MockedCardsAsBytes.Length, resultAsString1.Length);
            Assert.AreEqual(resultAsString1, resultAsString2);


            int diffPosition = -1;
            for(int i=0; i< MockedCardsAsBytes.Length; i++) {
                if(MockedCardsAsBytes[i] != resultAsString1[i]) {
                    diffPosition = i;
                    break;
                }
            }
            Assert.AreEqual(-1, diffPosition);
        }
    }
}
