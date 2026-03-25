
namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// DMC标签获取接口（HEV）
    /// </summary>
    public class DMCInfo : BaseRequest
    {
        public List<DMCInfo_SerialNo> SerialNos { get; set; } = new List<DMCInfo_SerialNo>();

    }
    public class DMCInfo_SerialNo
    {
        public string SerialNo { get; set; } = "";
    }
}
