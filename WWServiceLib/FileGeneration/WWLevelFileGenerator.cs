using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;

using WWCoreLib;
using WWCoreLib.DataStructures;

namespace WWServiceLib.FileGeneration {
    public class WWLevelFileGenerator : WWFileGeneratorBase {
        public override string FileName => WWFileName.LevelsFile;
        public WWLevelFileGenerator(int controllerId, DateTime timeStamp) : base(controllerId, timeStamp) { }
        public override byte[] Generate() {
            WWQuery.ClearHacLevels(ControllerId);
            WWLogger.LogThis(this, "Old levels cleared.", "", LogLevel.Debug);

            DataTable levelsTable = WWQuery.GetLevelsForController(ControllerId);
            DataTable pointsTable = WWQuery.GetPointsOfLevelsForController(ControllerId);
            DataTable specialTable = WWQuery.GetSpecialsOfLevelsForController(ControllerId);
            WWLogger.LogThis(this, "Levels data obtained.", "", LogLevel.Debug);

            WWCollection levels = new WWCollection(1000, new WWAccessLevel().StructSize);
            foreach (DataRow lvlRow in levelsTable.Rows) {
                WWAccessLevel lvl = new WWAccessLevel(lvlRow);
                lvl.SetPoints(pointsTable);
                lvl.SetSpecials(specialTable);
                WWQuery.AddHacLevel(ControllerId, lvl.Id, (short)levels.Count);
                levels.Add(lvl);
            }

            using (MemoryStream msLevels = new MemoryStream()) {
                msLevels.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(TimeStamp)), 0, 4);
                msLevels.Write(levels.ToBytes(), 0, levels.StructSize);
                return msLevels.ToArray();
            }
        }
    }
}
