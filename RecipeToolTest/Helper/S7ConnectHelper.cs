using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.Model;
using S7.Net.Types;

namespace RecipeToolTest.Helper
{
    public class S7ConnectHelper
    {
        private static Plc plc = new Plc(CpuType.S71500, "192.168.0.1", 0, 1); // 创建一个Plc实例
        public static void Connect(bool ONOFF)
        {
            try
            {
                if (ONOFF)
                {
                    plc.Open();
                }
                else
                {
                    plc.Close();
                }
            }
            catch //(Exception ex)
            {
                //MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
        public static object ReadADD(string ASName, DataTypeEnum DATAType, float Offset, int DB, int ID)
        {
            if (plc.IsConnected)
            {

                switch (DATAType)
                {
                    case DataTypeEnum.Bool:
                        return ((bool)plc.Read(DataType.DataBlock, DB, (int)Offset, VarType.Bit, 1, (byte)(Offset % 1 * 10))!).ToString(); // 再次读取确认写入, (byte)(Offset % 1 * 10);plc.Read(DataType.DataBlock, DB, 54, VarType.Bit, 1)
                    case DataTypeEnum.Int:
                        return ((Int16)plc.Read(DataType.DataBlock, DB, (int)Offset, VarType.Real, 1)!).ToString();
                    case DataTypeEnum.Float:
                        return ((float)plc.Read(DataType.DataBlock, DB, (int)Offset, VarType.LReal, 1)!).ToString();
                    case DataTypeEnum.String:
                        return plc.Read(DataType.DataBlock, DB, (int)Offset, VarType.String, 1)!;
                    default:
                        return "Null";
                }
            }
            else
            {
                return "Null";
            }
        }
        public static void WriteADD(DataTypeEnum DATAType, float Offset, int DB, string Value)
        {
            if (plc.IsConnected)
            {
                switch (DATAType)
                {
                    case DataTypeEnum.Bool:
                        plc.WriteAsync(DataType.DataBlock, DB, (int)Offset, bool.Parse(Value), (byte)(Offset % 1 * 10));
                        break;
                    case DataTypeEnum.Int:
                        plc.WriteAsync(DataType.DataBlock, DB, (int)Offset, Int16.Parse(Value));
                        break;
                    case DataTypeEnum.Float:
                        plc.WriteAsync(DataType.DataBlock, DB, (int)Offset, float.Parse(Value));
                        break;
                    case DataTypeEnum.String:
                        //plc.WriteAsync(DataType.DataBlock, DB, (int)Offset, Value.Length);
                        var bytes = S7.Net.Types.S7String.ToByteArray(Value,Encoding.ASCII.GetBytes(Value).Length);
                        plc.WriteBytesAsync(DataType.DataBlock, DB, (int)Offset, bytes);
                        break;
                    default: break;
                }
            }
        }

        public static void BuildPLC(CpuType cputype, string ipstring = "192.168.0.1")
        {
            plc.Close();
            plc = new Plc(cputype, ipstring, 0, 1);
            plc.Open();
        }
    }
}
