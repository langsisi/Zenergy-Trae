namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// 响应DMC标签获取接口（HEV）
    /// </summary>
    public class DMCInfoResponse : BaseResponse
    {
        public List<DMCInfoResponse_SerialNo> SerialNos { get; set; } = new List<DMCInfoResponse_SerialNo>();

    }
    public class DMCInfoResponse_SerialNo
    {
        public string SerialNo { get; set; } = "";
        public string DMCInfo { get; set; } = "";
    }
}
