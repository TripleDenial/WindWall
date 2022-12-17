using System;
using System.Collections;
using System.Data;
using System.IO;
using WWCoreLib;
using WWCoreLib.DataStructures;

namespace WWServiceLib.FileGeneration {
    class WWCardFileGenerator : WWFileGeneratorBase {
        public static int CardCountLimit { get; } = 8 << 15;
        public override string FileName => WWFileName.CardsFile;
        public WWCardFileGenerator(int controllerId, DateTime timeStamp) : base(controllerId, timeStamp) { }

        public override byte[] Generate() {
            using (MemoryStream ms = new MemoryStream()) {
                DataTable cardsTable = PrepareCardsTable();
                DataTable levelsTable = WWQuery.GetLevelsWithGroupsByControllerId(ControllerId);
                int root_index = GetAvlTreeRootIndex(cardsTable);
                WWLogger.LogThis(this, "Cards AVL-tree created.", "", LogLevel.Debug);

                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(TimeStamp)), 0, 4);
                ms.Write(BitConverter.GetBytes(root_index), 0, 4);
                ms.Write(BitConverter.GetBytes((uint)cardsTable.Rows.Count), 0, 4);

                PutCardIndexToBinaryStream(cardsTable.Rows.Count, ms);
                WWLogger.LogThis(this, "Cards-levels index created.", "", LogLevel.Debug);

                PutCardsToBinaryStream(cardsTable, levelsTable, ms);
                WWLogger.LogThis(this, "Cards data prepared.", "", LogLevel.Debug);
                return ms.ToArray();
            }
        }

        private static DataTable PrepareCardsTable() {
            DataTable cardsTable = WWQuery.GetCardholdersById(0, true);
            while(cardsTable.Rows.Count >= CardCountLimit) {
                cardsTable.Rows.RemoveAt(CardCountLimit);
            }
            cardsTable.Columns.Add("index_info", typeof(object));
            return cardsTable;
        }

        private static int GetAvlTreeRootIndex(DataTable cards) {
            AvlTreeNode root = null;
            foreach (DataRow row in cards.Rows) {
                if (ulong.TryParse(row["cardnumber"].ToString(), out ulong cardnumber)) {
                    row["index_info"] = new AvlTreeIndexInfo(cards.Rows.IndexOf(row), 0, -1, -1) { Data = cardnumber };
                    root = AvlTreeNode.Insert(root, (AvlTreeIndexInfo)row["index_info"]);
                } 
            }
            return root?.Index ?? 0;
        }

        private static void PutCardIndexToBinaryStream(int cardsCount, Stream ms) {
            for (int lvl = 0; lvl < 6; lvl++) {
                int bytesCountOnLvl = 1 << (lvl * 3);
                int cardsPerBitOfLvl = 1 << ((5 - lvl) * 3);
                BitArray bitsOfLvl = new BitArray(8 * bytesCountOnLvl);
                int fullBitsCountOnLevel = cardsCount / cardsPerBitOfLvl;                
                for (int j = 0; j < fullBitsCountOnLevel; j++)
                    bitsOfLvl[j] = true;
                ms.Write(WW.ToBytes(bitsOfLvl, true), 0, bytesCountOnLvl);
            }
        }

        private static void PutCardsToBinaryStream(DataTable cards, DataTable levels, Stream ms) {
            foreach (DataRow row in cards.Rows) {
                WWCardholder cardholder = new WWCardholder(row);
                if(row["access_group_id"] is short accessGroupId) {
                    short accessGroupTempId = row["access_group_temp_id"] is short groupId ? groupId : (short)-1;                    
                    cardholder.SetAccessFromLevelsTable(levels, accessGroupId, accessGroupTempId);
                }                
                ms.Write(cardholder.ToBytes(), 0, cardholder.StructSize);
            }
        }
    }
}
