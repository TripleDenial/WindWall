using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.IO;

namespace WWCoreLib.DataStructures {
    public class WWRegularMode : WWMode {
        public DateTime StartTimeMon { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeMon { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeTue { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeTue { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeWed { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeWed { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeThu { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeThu { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeFri { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeFri { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeSat { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeSat { get; set; } = WW.BaseDateTime;
        public DateTime StartTimeSun { get; set; } = WW.BaseDateTime;
        public DateTime EndTimeSun { get; set; } = WW.BaseDateTime;

        public WWRegularMode() : base() {
            Type = ModeType.Regular;
        }

        public WWRegularMode(DataRow _row) : base(_row) {
            Type = ModeType.Regular;
            
            if (_row.Table.Columns.Contains("mon_from") && _row["mon_from"] != DBNull.Value) StartTimeMon = DateTime.Parse(_row["mon_from"].ToString());
            if (_row.Table.Columns.Contains("mon_to") && _row["mon_to"] != DBNull.Value) EndTimeMon = DateTime.Parse(_row["mon_to"].ToString());
            if (_row.Table.Columns.Contains("tue_from") && _row["tue_from"] != DBNull.Value) StartTimeTue = DateTime.Parse(_row["tue_from"].ToString());
            if (_row.Table.Columns.Contains("tue_to") && _row["tue_to"] != DBNull.Value) EndTimeTue = DateTime.Parse(_row["tue_to"].ToString());
            if (_row.Table.Columns.Contains("wed_from") && _row["wed_from"] != DBNull.Value) StartTimeWed = DateTime.Parse(_row["wed_from"].ToString());
            if (_row.Table.Columns.Contains("wed_to") && _row["wed_to"] != DBNull.Value) EndTimeWed = DateTime.Parse(_row["wed_to"].ToString());
            if (_row.Table.Columns.Contains("thu_from") && _row["thu_from"] != DBNull.Value) StartTimeThu = DateTime.Parse(_row["thu_from"].ToString());
            if (_row.Table.Columns.Contains("thu_to") && _row["thu_to"] != DBNull.Value) EndTimeThu = DateTime.Parse(_row["thu_to"].ToString());
            if (_row.Table.Columns.Contains("fri_from") && _row["fri_from"] != DBNull.Value) StartTimeFri = DateTime.Parse(_row["fri_from"].ToString());
            if (_row.Table.Columns.Contains("fri_to") && _row["fri_to"] != DBNull.Value) EndTimeFri = DateTime.Parse(_row["fri_to"].ToString());
            if (_row.Table.Columns.Contains("sat_from") && _row["sat_from"] != DBNull.Value) StartTimeSat = DateTime.Parse(_row["sat_from"].ToString());
            if (_row.Table.Columns.Contains("sat_to") && _row["sat_to"] != DBNull.Value) EndTimeSat = DateTime.Parse(_row["sat_to"].ToString());
            if (_row.Table.Columns.Contains("sun_from") && _row["sun_from"] != DBNull.Value) StartTimeSun = DateTime.Parse(_row["sun_from"].ToString());
            if (_row.Table.Columns.Contains("sun_to") && _row["sun_to"] != DBNull.Value) EndTimeSun = DateTime.Parse(_row["sun_to"].ToString());
        }

        public override byte[] ToBytes() {
            using (MemoryStream ms = new MemoryStream()) {
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(StartDate)), 0, 4);
                ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(EndDate)), 0, 4);

                ms.Write(new byte[8], 0, 8);                

                ms.Write(WW.DateTimeToTimeBytes(StartTimeMon), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeMon), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeTue), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeTue), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeWed), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeWed), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeThu), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeThu), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeFri), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeFri), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeSat), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeSat), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(StartTimeSun), 0, 2);
                ms.Write(WW.DateTimeToTimeBytes(EndTimeSun), 0, 2);

                ms.WriteByte(CheckSumByte);
                return ms.ToArray();
            }
        }

        public static WWRegularMode Mode24on7 {
            get {
                WWRegularMode mode = new WWRegularMode() {
                    Id = 0,
                    Name = "Круглосуточно",
                    StartDate = DateTime.Now.AddYears(-5),
                    EndDate = DateTime.Now.AddYears(5),
                    StartTimeMon = DateTime.Today,
                    StartTimeTue = DateTime.Today,
                    StartTimeWed = DateTime.Today,
                    StartTimeThu = DateTime.Today,
                    StartTimeFri = DateTime.Today,
                    StartTimeSat = DateTime.Today,
                    StartTimeSun = DateTime.Today,
                    EndTimeMon = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeTue = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeWed = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeThu = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeFri = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeSat = DateTime.Today.AddHours(23).AddMinutes(59),
                    EndTimeSun = DateTime.Today.AddHours(23).AddMinutes(59),
                };
                return mode;
            }
        } 
    }
}
