using System;
using System.Data;
using System.IO;

using WWCoreLib;
using WWCoreLib.DataStructures;

namespace WWServiceLib.FileGeneration {
    public class WWPointFileGenerator : WWFileGeneratorBase {
        public override string FileName => WWFileName.CardsFile;
        public WWPointFileGenerator(int controllerId, DateTime timeStamp) : base(controllerId, timeStamp) { }
        public override byte[] Generate() {
            WWQuery.ClearHacPoints(ControllerId);
            WWLogger.LogThis(this, "Old points cleared.", "", LogLevel.Debug);

            DataTable pointsTable = WWQuery.GetPointsByControllerId(ControllerId);
            WWLogger.LogThis(this, "Points data obtained.", "", LogLevel.Debug);

            WWCollection points = new WWCollection(120, new WWPoint().StructSize);
            foreach(DataRow pointRow in pointsTable.Rows) {
                WWPoint point = new WWPoint(pointRow);
                WWQuery.AddHacPoint(ControllerId, point.Id, (byte)points.Count);
                points.Add(point);                
            }
            WWLogger.LogThis(this, "Points data prepared.", "", LogLevel.Debug);

            using (MemoryStream msPoints = new MemoryStream()) {
                msPoints.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(TimeStamp)), 0, 4);
                msPoints.Write(points.ToBytes(), 0, points.StructSize);                
                return msPoints.ToArray();
            }
        }
    }
}
