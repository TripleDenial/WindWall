using System;
using System.Collections;
using System.Linq;
using System.Data;
using System.IO;

namespace WWCoreLib.DataStructures {
	public class WWCardholder : IDataStructure {
		public int StructSize { get; } = 156;
		public int Id { get; }
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty;
		public string MiddleName { get; set; } = string.Empty;
		public ulong Cardnumber { get; set; } = ulong.MinValue;
		public string Description { get; set; } = string.Empty;
		public object Photo { get; set; }
		public DateTime BirthDate { get; set; } = WW.BaseDateTime;
		public object Service { get; set; }
		public object Department { get; set; }
		public object Position { get; set; }
		public int EmployeeNumber { get; set; } = int.MinValue;
		public int AccountNumber { get; set; } = int.MinValue;
		public DateTime ActiveFrom { get; set; } = WW.BaseDateTime;
		public DateTime ActiveTo { get; set; } = WW.BaseDateTime;
		public WWAccessGroup AccessGroup { get; set; }
		public object TempAccessGroup { get; set; }
		public object AccessType { get; set; }
		public int Pin { get; set; }
		public int BiometricId { get; set; } = int.MinValue;
		public bool UseBiometrics { get; set; }
		public bool Disabled { get; set; }
		public bool Blocked { get; set; }
		public bool DeleteOnExpire { get; set; }
		public AvlTreeIndexInfo IndexInfo { get; set; }

		public byte Flags {
			get {
				BitArray flags = new BitArray(new bool[] { Disabled, Pin > 0, true, true, UseBiometrics });
				return WW.ToBytes(flags)[0];
			}
		}

		public WWCardholder(int id) {
			Id = id;
		}

		public WWCardholder(DataRow row) {
			if (row.Table.Columns.Contains("id") && row["id"] != DBNull.Value) Id = Convert.ToInt32(row["id"]);
			else throw new Exception("Cardholder data is corrupted!");
			if (row.Table.Columns.Contains("firstname") && row["firstname"] != DBNull.Value) FirstName = row["firstname"].ToString();
			if (row.Table.Columns.Contains("lastname") && row["lastname"] != DBNull.Value) LastName = row["lastname"].ToString();
			if (row.Table.Columns.Contains("middlename") && row["middlename"] != DBNull.Value) MiddleName = row["middlename"].ToString();
			if (row.Table.Columns.Contains("cardnumber") && row["cardnumber"] != DBNull.Value) Cardnumber = Convert.ToUInt64(row["cardnumber"]);
			if (row.Table.Columns.Contains("description") && row["description"] != DBNull.Value) Description = row["description"].ToString();
			if (row.Table.Columns.Contains("photo_id") && row["photo_id"] != DBNull.Value) Photo = row["photo_id"];
			if (row.Table.Columns.Contains("birthdate") && row["birthdate"] != DBNull.Value) BirthDate = (DateTime)row["birthdate"];
			if (row.Table.Columns.Contains("service_id") && row["service_id"] != DBNull.Value) Service = row["service_id"];
			if (row.Table.Columns.Contains("department_id") && row["department_id"] != DBNull.Value) Department = row["department_id"];
			if (row.Table.Columns.Contains("position_id") && row["position_id"] != DBNull.Value) Position = row["position_id"];
			if (row.Table.Columns.Contains("employee_number") && row["employee_number"] != DBNull.Value) EmployeeNumber = Convert.ToInt32(row["employee_number"]);
			if (row.Table.Columns.Contains("account_number") && row["account_number"] != DBNull.Value) AccountNumber = Convert.ToInt32(row["account_number"]);
			if (row.Table.Columns.Contains("active_from") && row["active_from"] != DBNull.Value) ActiveFrom = (DateTime)row["active_from"];
			if (row.Table.Columns.Contains("active_to") && row["active_to"] != DBNull.Value) ActiveTo = (DateTime)row["active_to"];
			if (row.Table.Columns.Contains("access_type_id") && row["access_type_id"] != DBNull.Value) AccessType = row["access_type_id"];
			if (row.Table.Columns.Contains("pin") && row["pin"] != DBNull.Value) Pin = Convert.ToInt32(row["pin"]);
			if (row.Table.Columns.Contains("biometric_id") && row["biometric_id"] != DBNull.Value) BiometricId = Convert.ToInt32(row["biometric_id"]);
			if (row.Table.Columns.Contains("use_biometrics") && row["use_biometrics"] != DBNull.Value) UseBiometrics = (bool)row["use_biometrics"];
			if (row.Table.Columns.Contains("disabled") && row["disabled"] != DBNull.Value) Disabled = (bool)row["disabled"];
			if (row.Table.Columns.Contains("blocked") && row["blocked"] != DBNull.Value) Blocked = (bool)row["blocked"];
			if (row.Table.Columns.Contains("delete_on_expire") && row["delete_on_expire"] != DBNull.Value) DeleteOnExpire = (bool)row["delete_on_expire"];
			if (row.Table.Columns.Contains("index_info") && row["index_info"] != DBNull.Value) IndexInfo = (AvlTreeIndexInfo)row["index_info"];
		}

		public byte[] ToBytes() {
			using (MemoryStream ms = new MemoryStream()) {
				ms.Write(BitConverter.GetBytes(Cardnumber), 0, 8);
				WWLogger.LogThis(this, $"Cardnumber {Cardnumber} set.", "", LogLevel.CardDebug);
				ms.Write(IndexInfo.ToBytes(), 0, IndexInfo.StructSize);
				WWLogger.LogThis(this, "Tree parameters set.", "", LogLevel.CardDebug);
				if (Pin > 0) {
					ms.WriteByte((byte)Pin.ToString().Length);
					ms.Write(BitConverter.GetBytes(Pin), 0, 4);
					WWLogger.LogThis(this, "PIN set.", "", LogLevel.CardDebug);
				} else {
					ms.Write(new byte[5], 0, 5);
					WWLogger.LogThis(this, "PIN unset.", "", LogLevel.CardDebug);
				}
				ms.WriteByte(Flags);
				WWLogger.LogThis(this, "Flags set.", "", LogLevel.CardDebug);
				byte[] accessGroupBytes = AccessGroup?.ToBytes() ?? new byte[new WWAccessGroup().StructSize];
				ms.Write(accessGroupBytes, 0, accessGroupBytes.Length);				
				WWLogger.LogThis(this, "Levels set.", "", LogLevel.CardDebug);
				ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(ActiveFrom)), 0, 4);
				ms.Write(BitConverter.GetBytes(WW.DateTimeToSeconds(ActiveTo)), 0, 4);
				WWLogger.LogThis(this, "Active period set.", "", LogLevel.CardDebug);
				return ms.ToArray();
			}				
		}

		public void SetAccessFromLevelsTable(DataTable levelsTable, short accessGroupId, short accessGroupIdTemp) {
			if(accessGroupId == -1) return;            

			AccessGroup = new WWAccessGroup() { Id = accessGroupId };			
			if (accessGroupIdTemp != -1) {
				AccessGroup.TempGroup = new WWAccessGroup() { Id = accessGroupIdTemp };
			}			
			foreach (DataRow levelRow in levelsTable.Select($"access_group_id IN ({accessGroupId}, {accessGroupIdTemp})")) {
				WWAccessLevel level = new WWAccessLevel(levelRow);
				if((short)levelRow["access_group_id"] == accessGroupId)
					AccessGroup.Levels.Add(level);
				else
					AccessGroup.TempGroup.Levels.Add(level);							
			}
		}
	}
}
