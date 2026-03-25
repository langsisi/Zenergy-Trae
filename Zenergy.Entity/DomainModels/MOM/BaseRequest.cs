namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// 请求基类
    /// </summary>
    public class BaseRequest
    {
        public string Software { get; set; } = "UW-CSB";/*上位机软件名称*/
        public string EquipmentCode { get; set; } = "P06CS0101";/*设备编号*/
    }
}
