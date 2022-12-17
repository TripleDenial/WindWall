using System;
using System.Data;

namespace WWCoreLib.DataStructures {
    public class WWPoint : IDataStructure {
        public int StructSize { get; } = 37;
        public byte CheckSumByte { get; } = 0xAA;
        public int Id { get; set; }
        public int PlaceId { get; }
        public string Name { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public byte PointIdOnHac { get; set; }
        public byte Line { get; set; }
        public byte ImsNumber { get; set; }
        public byte LockType { get; set; }
        public byte RelayNumber { get; set; }
        public byte[] EventMask { get; } = new byte[4];
        public ushort HolddownTimer { get; set; }
        public byte Devices { get; set; }
        public byte Directions { get; set; }
        public byte[] DeviceTypes { get; } = new byte[8];
        public byte[] DeviceProtocols { get; } = new byte[8];
        public byte[] DeviceAddress { get; } = new byte[8];

        public WWPoint() {
        }

        public WWPoint(DataRow row) {
            Id = Convert.ToInt32(WW.GetValue(row, "id", 0));
            Name = WW.GetValue(row, "name", string.Empty).ToString();
            ShortName = WW.GetValue(row, "shortname", string.Empty).ToString();
            PlaceId = Convert.ToInt32(WW.GetValue(row, "place_id", 0));
            PointIdOnHac = (byte)WW.GetValue(row, "point_on_hac", byte.MinValue);
            Line = (byte)WW.GetValue(row, "chain_num", (byte)0);
            ImsNumber = (byte)WW.GetValue(row, "ims_num", (byte)0);
            LockType = (byte)WW.GetValue(row, "lock_type_id", (byte)0);
            RelayNumber = (byte)WW.GetValue(row, "relay", (byte)0);
            EventMask = (byte[])WW.GetValue(row, "controlled_parameters", new byte[4]);
            HolddownTimer = Convert.ToUInt16(WW.GetValue(row, "holddown", 0));
            Devices = ((byte[])WW.GetValue(row, "devices", new byte[1]))[0];
            Directions = ((byte[])WW.GetValue(row, "directions", new byte[1]))[0];
            DeviceTypes = (byte[])WW.GetValue(row, "devices_type", new byte[8]);
            DeviceProtocols = (byte[])WW.GetValue(row, "devices_protocol", new byte[8]);
            DeviceAddress = (byte[])WW.GetValue(row, "devices_address", new byte[8]);
        }

        public byte[] ToBytes() {
            byte[] result = new byte[StructSize];
            int i = 0;
            result[i++] = Line;
            result[i++] = ImsNumber;
            result[i++] = LockType;
            result[i++] = RelayNumber;
            for (int j = EventMask.Length - 1; j >= 0; j--)
                result[i++] = EventMask[j];            
            foreach (byte b in BitConverter.GetBytes(HolddownTimer))
                result[i++] = b;
            result[i++] = Devices;
            result[i++] = Directions;
            for (int j = 0; j < 8; j++)
            {
                result[i++] = DeviceTypes[j];
                result[i++] = DeviceProtocols[j];
                result[i++] = DeviceAddress[j];
            }
            result[i++] = CheckSumByte;
            return result;                
        }
    }
}
