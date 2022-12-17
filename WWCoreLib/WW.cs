using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Data;

namespace WWCoreLib
{
    /// <summary>
    /// Provides methods for basic bytes, DateTime and numerics conversions.
    /// </summary>
    public static class WW
    {
        #region DateTimes

        /// <summary>
        /// Gets or sets base DateTime to compare with other ones.
        /// </summary>
        public static DateTime BaseDateTime { get; set; } = DateTime.Parse("2010-01-01 00:00:00");

        /// <summary>
        /// Total amount of seconds passed from the base to the specified datetime.
        /// </summary>
        /// <param name="date">DateTime to compare with the base.</param>
        /// <returns>Number of seconds passed between the base and specified DateTime.</returns>
        public static UInt32 DateTimeToSeconds(DateTime date)
        {
            TimeSpan ts = date.Subtract(BaseDateTime);
            return (UInt32)ts.TotalSeconds;
        }

        /// <summary>
        /// Gets DateTime by the number of seconds passed after the base DateTime.
        /// </summary>
        /// <param name="sec">Seconds passed after base DateTime.</param>
        /// <returns>DateTime defined by seconds passed after the base DateTime.</returns>
        public static DateTime SecondsToDateTime(UInt32 sec)
        {
            return BaseDateTime.AddSeconds(sec);
        }

        /// <summary>
        /// Converts time of day to 2-bytes format, containing hour and minute parts.
        /// </summary>
        /// <param name="dt">DateTime to convert</param>
        /// <returns>Byte array: 0 - hour, 1 - minute.</returns>
        public static byte[] DateTimeToTimeBytes(DateTime dt)
        {
            if (dt.GetType() == DateTime.Now.GetType())
                return new byte[] { (byte)dt.Hour, (byte)dt.Minute };
            else
                return new byte[2];
        }

        /// <summary>
        /// Converts DateTime to Binary-Coded Decimal format.
        /// </summary>
        /// <param name="arg">DateTime to convert.</param>
        /// <returns>Byte array of 7 element, containing year (2 elements), month, day, hours, minutes and seconds.</returns>
        public static byte[] ToBCD(DateTime dt)
        {
            byte[] res = new byte[7];
            res[0] = (byte)(((dt.Year / 1000) << 4) + ((dt.Year % 1000) / 100));
            res[1] = (byte)((((dt.Year % 100) / 10) << 4) + (dt.Year % 10));
            res[2] = (byte)(((dt.Month / 10) << 4) + (dt.Month % 10));
            res[3] = (byte)(((dt.Day / 10) << 4) + (dt.Day % 10));
            res[4] = (byte)(((dt.Hour / 10) << 4) + (dt.Hour % 10));
            res[5] = (byte)(((dt.Minute / 10) << 4) + (dt.Minute % 10));
            res[6] = (byte)(((dt.Second / 10) << 4) + (dt.Second % 10));
            return res;
        }

        /// <summary>
        /// Converts DateTime to byte array.
        /// </summary>
        /// <param name="arg">DateTime to convert.</param>
        /// <returns>Byte array of 7 element, containing year (2 elements), month, day, hours, minutes and seconds.</returns>
        public static byte[] ToBytes(DateTime dt)
        {
            byte[] bytes = new byte[7];
            bytes[0] = ToBigEndian((UInt16)dt.Year)[0];
            bytes[1] = ToBigEndian((UInt16)dt.Year)[1];
            bytes[2] = (byte)dt.Month;
            bytes[3] = (byte)dt.Day;
            bytes[4] = (byte)dt.Hour;
            bytes[5] = (byte)dt.Minute;
            bytes[6] = (byte)dt.Second;
            return bytes;
        }

        #endregion

        #region BigEndian-Conversion

        /// <summary>
        /// Converts UInt64 to byte array with Big-Endian order.
        /// </summary>
        /// <param name="val">UInt64 to convert.</param>
        /// <returns>Byte array with Big-Endian order, representing the number.</returns>
        public static byte[] ToBigEndian(UInt64 val)
        {
            if (!BitConverter.IsLittleEndian) return BitConverter.GetBytes(val);
            else return new byte[] { (byte)(val >> 56), (byte)(val >> 48), (byte)(val >> 40), (byte)(val >> 32),
                (byte)(val >> 24), (byte)(val >> 16), (byte)(val >> 8), (byte)val };
        }

        /// <summary>
        /// Converts UInt32 to byte array with Big-Endian order.
        /// </summary>
        /// <param name="val">UInt32 to convert.</param>
        /// <returns>Byte array with Big-Endian order, representing the number.</returns>
        public static byte[] ToBigEndian(UInt32 val)
        {
            if (!BitConverter.IsLittleEndian) return BitConverter.GetBytes(val);
            else return new byte[] { (byte)(val >> 24), (byte)(val >> 16), (byte)(val >> 8), (byte)val };
        }

        /// <summary>
        /// Converts UInt16 to byte array with Big-Endian order.
        /// </summary>
        /// <param name="val">UInt16 to convert.</param>
        /// <returns>Byte array with Big-Endian order, representing the number.</returns>
        public static byte[] ToBigEndian(UInt16 val)
        {
            if (!BitConverter.IsLittleEndian) return BitConverter.GetBytes(val);
            else return new byte[] { (byte)(val >> 8), (byte)val };
        }

        /// <summary>
        /// Converts Int16 to byte array with Big-Endian order.
        /// </summary>
        /// <param name="val">Int16 to convert.</param>
        /// <returns>Byte array with Big-Endian order, representing the number.</returns>
        public static byte[] ToBigEndian(Int16 val)
        {
            if (!BitConverter.IsLittleEndian) return BitConverter.GetBytes(val);
            else return new byte[] { (byte)(val >> 8), (byte)val };
        }

        /// <summary>
        /// Converts byte array with Big-Endian order to UInt64.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>        
        /// <returns>UInt64 number with correct byte order.</returns>
        public static UInt64 ToUInt64(byte[] src)
        {
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(src);
                return BitConverter.ToUInt64(src, 0);
                //UInt64 res = 0;
                //for (int i = 0; i < src.Length; i++)                
                //    res = res + (UInt64)src[src.Length - 1 - i] << (8 * i);                
                //return res;
            }
            else
                return BitConverter.ToUInt64(src, 0);
        }

        /// <summary>
        /// Converts byte array with Big-Endian order to UInt32.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>        
        /// <returns>UInt32 number with correct byte order.</returns>
        public static UInt32 ToUInt32(byte[] src)
        {
            if (BitConverter.IsLittleEndian)
            {
                UInt32 res = 0;
                for (int i = 0; i < src.Length; i++)
                    res = (UInt32)(res + (src[src.Length - 1 - i] << (8 * i)));
                return res;
            }
            else
                return BitConverter.ToUInt32(src, 0);
        }

        /// <summary>
        /// Converts byte array with Big-Endian order to UInt16.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>        
        /// <returns>UInt16 number with correct byte order.</returns>
        public static UInt16 ToUInt16(byte[] src)
        {
            if (BitConverter.IsLittleEndian)
            {
                UInt16 res = 0;
                for (int i = 0; i < src.Length; i++)
                    res = (UInt16)(res + (src[src.Length - 1 - i] << (8 * i)));
                return res;
            }
            else
                return BitConverter.ToUInt16(src, 0);
        }

        /// <summary>
        /// Converts byte array with Big-Endian order to Int32.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>        
        /// <returns>Int32 number with correct byte order.</returns>
        public static Int32 ToInt32(byte[] src)
        {
            if (BitConverter.IsLittleEndian)
            {
                Int32 res = 0;
                for (int i = 0; i < src.Length; i++)
                    res = (Int32)(res + (src[src.Length - 1 - i] << (8 * i)));
                return res;
            }
            else
                return BitConverter.ToInt32(src, 0);
        }

        /// <summary>
        /// Converts byte array with Big-Endian order to Int16.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>        
        /// <returns>Int16 number with correct byte order.</returns>
        public static Int16 ToInt16(byte[] src)
        {
            if (BitConverter.IsLittleEndian)
            {
                Int16 res = 0;
                for (int i = 0; i < src.Length; i++)
                    res = (Int16)(res + (src[src.Length - 1 - i] << (8 * i)));
                return res;
            }
            else
                return BitConverter.ToInt16(src, 0);
        }

        #endregion

        #region String-Conversion

        /// <summary>
        /// Returns string representation with floating point of UInt16 value.
        /// </summary>
        /// <param name="v">UInt16 value to represent.</param>
        /// <param name="maximum">Maximum possible value of given UInt16, which also defines the weight of one unit.</param>
        /// <returns>String with floating point number (1 digit after point).</returns>
        public static string VoltageToString(UInt16 v, float maximum = 40)
        {
            float voltage = maximum / (float)UInt16.MaxValue;
            voltage *= v;
            return voltage.ToString("F1");
        }

        /// <summary>
        /// Returns string representation with floating point of Int16 value.
        /// </summary>
        /// <param name="v">Int16 value to represent.</param>
        /// <param name="maximum">Maximum possible value of given Int16, which also defines the weight of one unit and minmum possible value.</param>
        /// <returns>String with floating point number (1 digit after point).</returns>
        public static string TemperatureToString(Int16 t, float maximum = 50)
        {
            float temp = maximum / (float)Int16.MaxValue;
            temp *= t;
            return temp.ToString("F1");
        }

        /// <summary>
        /// Returns string with HEX representation of byte array.
        /// </summary>
        /// <param name="bytes">Byte array to represent.</param>
        /// <param name="separator">String to put between bytes.</param>
        /// <returns>String containing byte array in HEX format.</returns>
        public static string ToString(byte[] bytes, string separator = "")
        {
            if (bytes == null) return "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
                sb.Append(i == 0 ? "" : separator).Append(bytes[i].ToString("X2"));
            return sb.ToString();
        }

        /// <summary>
        /// Returns string with text representation of BitArray.
        /// </summary>
        /// <param name="ba">BitArray to represent.</param>
        /// <param name="separator">String to put between bytes.</param>
        /// <returns>String containing sequence of 1 for TRUE bits and 0 for FALSE bits of BitArray.</returns>
        public static string ToString(BitArray ba, string separator = "")
        {
            if (ba == null) return "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < ba.Length; i++)
                sb.Append(i == 0 ? "" : separator).Append(ba[i] ? "1" : "0");
            return sb.ToString();
        }

        /// <summary>
        /// Returns Int32 consisting of bytes, representing IP-address octets.
        /// </summary>
        /// <param name="ip">String containing IP-address.</param>
        /// <returns>Int32 number, where the highest byte contains the highest IP-address octet.</returns>
        public static int IpStrToInt(string ip)
        {
            string[] nums = ip.Split('.', ',', ':');
            int res = byte.Parse(nums[3]);
            res += (byte.Parse(nums[2]) << 8);
            res += (byte.Parse(nums[1]) << 16);
            res += (byte.Parse(nums[0]) << 24);
            return res;
        }

        /// <summary>
        /// Providing test representations for dictionary-type values.
        /// </summary>
        /// <param name="dict">Value to represent as a string.</param>
        /// <param name="sb">StringBuilder used to pack string into.</param>
        public static void DictionaryToString(Dictionary<string, object> dict, StringBuilder sb)
        {
            if (dict == null) return;
            if (sb == null) sb = new StringBuilder();
            foreach (string key in dict.Keys)
            {
                if (key.ToLower() == "size")
                    continue;                                       // do not include size inforamtion
                string str = (long.TryParse(key, out long keylong) ? " " : "\r\n\t") + key + ": ";
                object val = dict[key];
                if (val.GetType().Name == "String") str += val;
                else if (val.GetType().Name == "Boolean")
                    str += (bool)val ? "TRUE" : "FALSE";
                else if (val.GetType().Name == "DateTime")
                    str += ((DateTime)val).ToString("yyyy-MM-dd HH:mm:ss.sss");
                else if (val.GetType().Name == "Byte[]")
                {
                    if (((byte[])val).Length > 256 || key == "filedata" || key == "certificate" || key == "photofile")                        
                        str += ((byte[])val).Length + " bytes";     // do not include binary data
                    else str += ToString((byte[])val, " ");
                }
                else if (val.GetType().Name == "BitArray")
                {
                    if (long.TryParse(key, out keylong) && !((BitArray)val)[0])
                        continue;                                   // do not include BitArrays with zero 0-bit
                    str += ToString((BitArray)val);
                }
                else if (val.GetType().Name == "UInt16" && key == "request_type" && (UInt16)val != 0)                    
                    str += (WWPurpose)val;                          // include enumeration names instead of numbers
                else str += val.ToString();
                sb.Append(str);
            }
        }

        public static Dictionary<string, string> StringToDictionary(string src) {
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            string[] strings = src.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string condition in strings)
                if (condition.Contains("="))
                    parameters.Add(condition.Split('=')[0].Trim(), condition.Split('=')[1].Trim());
                else
                    parameters.Add(condition.Trim(), string.Empty);
            return parameters;
        }

        public static ushort ToUInt16(string _src, bool _emptyToZero = false) {
            if (_src.Trim().Length == 0 && _emptyToZero)
                return 0;
            return ushort.Parse(_src.Trim());
        }

        public static int ToInt32(string _src, bool _emptyToZero = false) {
            if (_src.Trim().Length == 0 && _emptyToZero)
                return 0;
            return int.Parse(_src.Trim());
        }

        #endregion

        #region Arrays

        /// <summary>
        /// Creates new array containing a part of source array.
        /// </summary>
        /// <param name="src">Array part of with should be used to create new array.</param>
        /// <param name="startPosition">Index of source array pointing the beginning of target part.</param>
        /// <param name="length">Length of target part.</param>
        /// <returns>New array containing a part of source array.</returns>
        public static byte[] SubArray(ref byte[] src, uint startPosition, uint length)
        {
            byte[] res = new byte[length];
            if (src.Length > startPosition)
                if (src.Length >= startPosition + length)
                    Buffer.BlockCopy(src, (int)startPosition, res, 0, (int)length);
                else
                    Buffer.BlockCopy(src, (int)startPosition, res, 0, (int)(src.Length - startPosition));
            return res;
        }

        /// <summary>
        /// Concatenates serveral byte arrays one after another, creating new byte array, containing all of them.
        /// </summary>
        /// <param name="arrays">Array of byte arrays to concatenate.</param>        
        /// <returns>New byte array containing all provided byte arrays one after another.</returns>
        public static byte[] ConcatArrays(params byte[][] arrays)
        {
            if (arrays.Length < 1) return null;
            else if (arrays.Length == 1) return arrays[0];
            else
            {
                int size = 0;
                for (int i = 0; i < arrays.Length; i++)
                    if (arrays[i] != null)
                        size += arrays[i].Length;
                byte[] result = new byte[size];
                size = 0;
                for (int i = 0; i < arrays.Length; i++)
                    if (arrays[i] != null)
                    {
                        Buffer.BlockCopy(arrays[i], 0, result, size, arrays[i].Length);
                        size += arrays[i].Length;
                    }
                return result;
            }
        }

        /// <summary>
        /// Converts byte array to BitArray with a bit for every bit of every byte within.
        /// </summary>
        /// <param name="src">Byte array to convert.</param>
        /// <returns>BitArray with straight order of bytes and reversed order of bits.</returns>
        public static BitArray ToBitArray(params byte[] src)
        {
            BitArray ba = new BitArray(src.Length * 8);
            for (int i = 0; i < src.Length; i++)
                for (int j = 0; j < 8; j++)
                    ba.Set((src.Length - 1 - i) * 8 + 7 - j, (src[i] & (1 << (7 - j))) != 0);
            return ba;
        }

        /// <summary>
        /// Converts bool array to BitArray.
        /// </summary>
        /// <param name="src">Bool array to convert.</param>
        /// <returns>Result BitArray. </returns>
        public static BitArray ToBitArray(params bool[] src)
        {
            return new BitArray(src);
        }

        /// <summary>
        /// Converts BitArray to byte array with straight order of bits and reversed order of bytes. Suppots reversion of bitsand bytes.
        /// </summary>
        /// <param name="ba">BitArray to convert.</param>
        /// <param name="reverse">Set TRUE to get array with strainght order of bytes and reversed order of bits.</param>
        /// <returns>Result byte array with size of BitArray length divided by 8. Rounding to greater.</returns>
        public static byte[] ToBytes(BitArray ba, bool reverse = false)
        {
            byte[] bytes = new byte[ba.Length / 8 + ((ba.Length % 8 > 0) ? 1 : 0)];

            for (int i = 0; i < ba.Length; i++)
            {
                int bytePos = reverse ? i / 8 : bytes.Length - 1 - i / 8;
                int bitPos = reverse ? 7 - i % 8 : i % 8;
                bytes[bytePos] += (byte)((ba[i] ? 1 : 0) << (bitPos));
            }

            return bytes;
        }

        /// <summary>
        /// Converts unsigned integer number to Binary-Coded Decimal format.
        /// </summary>
        /// <param name="number">Number to convert.</param>
        /// <param name="digits">How many digits of given number should be coded into BCD.</param>
        /// <returns>Byte array containing given number in BCD-format.</returns>
        public static byte[] ToBCD(uint number, int digits)
        {
            int length = digits / 2 + digits % 2;
            byte[] res = new byte[length];
            for (int i = 0; i < length; i++)
            {
                int bottom = 1;
                for (int j = 0; j < 2 * i; j++)
                    bottom *= 10;
                int middle = bottom * 10;
                long top = (long)middle * 10;
                res[length - 1 - i] = (byte)((((number % top) / middle) << 4)
                    + (number % middle) / bottom);
            }
            return res;
        }

        #endregion

        #region Others

        /// <summary>
        /// Performs check if given value is null, DBNull or empty string.
        /// </summary>
        /// <param name="val">Value to check</param>
        /// <returns>True if null, DBNull or empty string.</returns>
        public static bool NoE(object val) {
            return (val == null || val == DBNull.Value || val.ToString() == "");
        }

        public static object GetValue(DataRow _row, string _column, object _default) {
            if (!_row.Table.Columns.Contains(_column)) return _default;
            if (NoE(_row[_column])) return _default;
            return _row[_column];
        }

        /// <summary>
        /// Checks if there is already started WindWall process. Throws exception if it exists.
        /// </summary>
        public static void DuplicateCheck()
        {
            Process[] result = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
            if (result.Length > 1)
            {
                Exception ex = new Exception("Другой экземпляр приложения "
                    + Process.GetCurrentProcess().ProcessName
                    + " уже запущен. Запуск второго экземпляра невозможен.");
                ex.Data.Add("duplicate", true);
                throw ex;
            }
        }

        #endregion
    }
    
}
