using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Services.Implementations.DeviceService.EIP_Inovance
{
    /// <summary>
    /// EIP标签类
    /// </summary>
    public class EIPTag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public EIPDataType DataType { get; set; }

        /// <summary>
        /// 变量类型
        /// </summary>
        public EIPVarType VarType { get; set; }

        /// <summary>
        /// 起始地址
        /// </summary>
        public int StartAddress { get; set; }

        /// <summary>
        /// 变量数量
        /// </summary>
        public int VarCount { get; set; } = 1;

        /// <summary>
        /// 标签值
        /// </summary>
        public object Value { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="name">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="varCount">变量数量</param>
        public EIPTag(string name, EIPDataType dataType, int startAddress, EIPVarType varType, int varCount = 1)
        {
            Name = name;
            DataType = dataType;
            StartAddress = startAddress;
            VarType = varType;
            VarCount = varCount;
        }

        /// <summary>
        /// 构造函数（带值）
        /// </summary>
        /// <param name="name">标签名称</param>
        /// <param name="dataType">数据类型</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="varType">变量类型</param>
        /// <param name="value">值</param>
        public EIPTag(string name, EIPDataType dataType, int startAddress, EIPVarType varType, object value)
            : this(name, dataType, startAddress, varType, 1)
        {
            Value = value;
        }

        /// <summary>
        /// 构造函数（从地址字符串解析）
        /// </summary>
        /// <param name="address">地址字符串，如 "D0:BOOL" 或 "W10:INT"</param>
        public EIPTag(string address)
        {
            ParseAddress(address);
        }

        /// <summary>
        /// 构造函数（从地址字符串解析，带值）
        /// </summary>
        /// <param name="address">地址字符串</param>
        /// <param name="value">值</param>
        public EIPTag(string address, object value)
        {
            ParseAddress(address);
            Value = value;
        }

        /// <summary>
        /// 解析地址字符串
        /// </summary>
        /// <param name="address">地址字符串</param>
        private void ParseAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("地址不能为空", nameof(address));
            }

            Name = address;

            var parts = address.Split(':');
            if (parts.Length != 2)
            {
                throw new ArgumentException($"地址格式错误: {address}", nameof(address));
            }

            var addrPart = parts[0];
            var typePart = parts[1];

            // 解析数据类型和地址
            var typeChar = addrPart[0];
            var addrStr = addrPart.Substring(1);

            DataType = ParseDataType(typeChar);
            StartAddress = int.Parse(addrStr);
            VarType = ParseVarType(typePart);
        }

        /// <summary>
        /// 解析数据类型
        /// </summary>
        private EIPDataType ParseDataType(char typeChar)
        {
            switch (char.ToUpper(typeChar))
            {
                case 'X':
                case 'I':
                    return EIPDataType.Input;
                case 'Y':
                case 'O':
                    return EIPDataType.Output;
                case 'M':
                    return EIPDataType.Memory;
                case 'D':
                    return EIPDataType.Data;
                case 'T':
                    return EIPDataType.Timer;
                case 'C':
                    return EIPDataType.Counter;
                default:
                    throw new ArgumentException($"不支持的数据类型: {typeChar}");
            }
        }

        /// <summary>
        /// 解析变量类型
        /// </summary>
        private EIPVarType ParseVarType(string typeStr)
        {
            switch (typeStr.ToUpper())
            {
                case "BOOL":
                    return EIPVarType.Bool;
                case "BYTE":
                    return EIPVarType.Byte;
                case "WORD":
                    return EIPVarType.Word;
                case "DWORD":
                    return EIPVarType.DWord;
                case "INT":
                    return EIPVarType.Int;
                case "DINT":
                    return EIPVarType.DInt;
                case "REAL":
                    return EIPVarType.Real;
                case "STRING":
                    return EIPVarType.String;
                default:
                    throw new ArgumentException($"不支持的变量类型: {typeStr}");
            }
        }

        /// <summary>
        /// 转换为地址字符串
        /// </summary>
        public override string ToString()
        {
            var typeChar = DataType switch
            {
                EIPDataType.Input => 'X',
                EIPDataType.Output => 'Y',
                EIPDataType.Memory => 'M',
                EIPDataType.Data => 'D',
                EIPDataType.Timer => 'T',
                EIPDataType.Counter => 'C',
                _ => 'D'
            };

            return $"{typeChar}{StartAddress}:{VarType}";
        }
    }

    /// <summary>
    /// EIP数据类型
    /// </summary>
    public enum EIPDataType
    {
        /// <summary>
        /// 输入
        /// </summary>
        Input = 1,

        /// <summary>
        /// 输出
        /// </summary>
        Output = 2,

        /// <summary>
        /// 中间继电器
        /// </summary>
        Memory = 3,

        /// <summary>
        /// 数据寄存器
        /// </summary>
        Data = 4,

        /// <summary>
        /// 定时器
        /// </summary>
        Timer = 5,

        /// <summary>
        /// 计数器
        /// </summary>
        Counter = 6
    }

    /// <summary>
    /// EIP变量类型
    /// </summary>
    public enum EIPVarType
    {
        /// <summary>
        /// 布尔型
        /// </summary>
        Bool = 1,

        /// <summary>
        /// 字节型
        /// </summary>
        Byte = 2,

        /// <summary>
        /// 字
        /// </summary>
        Word = 3,

        /// <summary>
        /// 双字
        /// </summary>
        DWord = 4,

        /// <summary>
        /// 整型
        /// </summary>
        Int = 5,

        /// <summary>
        /// 双整型
        /// </summary>
        DInt = 6,

        /// <summary>
        /// 实型
        /// </summary>
        Real = 7,

        /// <summary>
        /// 字符串
        /// </summary>
        String = 8
    }
}
