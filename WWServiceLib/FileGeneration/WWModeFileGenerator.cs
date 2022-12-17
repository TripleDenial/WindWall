using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;

using WWCoreLib;
using WWCoreLib.DataStructures;

namespace WWServiceLib.FileGeneration {
    public class WWModeFileGenerator : WWFileGeneratorBase {
        public override string FileName => WWFileName.ModesFile;
        public WWModeFileGenerator(int controllerId, DateTime timeStamp) : base(controllerId, timeStamp) { }
        public override byte[] Generate() {
            DeleteOldData();
            WWLogger.LogThis(this, "Old modes cleared.", "", LogLevel.Debug);            
            DataTable regulars = WWQuery.GetRegularsByControllerId(ControllerId);
            DataTable specials = WWQuery.GetSpecialsByControllerId(ControllerId);
            WWLogger.LogThis(this, "Modes data obtained.", regulars.TableName + "\r\n" + specials.TableName, LogLevel.Debug);

            WWCollection regularModes = GetRegularModesCollection(regulars, ControllerId);
            WWCollection specialModes = GetSpecialModesCollection(specials, ControllerId);
            WWLogger.LogThis(this, "Modes data prepared.", "", LogLevel.Debug);

            using (MemoryStream msPeriods = new MemoryStream()) {
                msPeriods.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(TimeStamp)), 0, 4);
                msPeriods.Write(regularModes.ToBytes(), 0, regularModes.StructSize);
                msPeriods.Write(specialModes.ToBytes(), 0, specialModes.StructSize);                
                WWLogger.LogThis(this, "Modes file created.", "", LogLevel.Debug);
                return msPeriods.ToArray();
            }            
        }

        private void DeleteOldData() {
            WWQuery.ClearHacRegular(ControllerId);
            WWQuery.ClearHacSpecial(ControllerId);
        }

        private WWCollection GetRegularModesCollection(DataTable _regularsTable, int _controllerId) {
            WWCollection regularModes = new WWCollection(30, new WWRegularMode().StructSize);
            foreach (DataRow modeRow in _regularsTable.Rows) {
                WWMode regular = new WWRegularMode(modeRow);
                WWLogger.LogThis(this, "Reqular mode has been created.", "", LogLevel.FullDebug);
                WWQuery.AddHacReqular(_controllerId, regular.Id, (byte)regularModes.Count);
                regularModes.Add(regular);
            }
            return regularModes;
        }

        private WWCollection GetSpecialModesCollection(DataTable _specialsTable, int _controllerId) {
            WWCollection specialModes = new WWCollection(50, new WWSpecialMode().StructSize);
            foreach (DataRow modeRow in _specialsTable.Rows) {
                WWMode special = new WWSpecialMode(modeRow);
                WWLogger.LogThis(this, "Special mode has been created.", "", LogLevel.FullDebug);
                WWQuery.AddHacSpecial(_controllerId, special.Id, (byte)specialModes.Count);
                specialModes.Add(special);
            }
            return specialModes;
        }
    }
}
