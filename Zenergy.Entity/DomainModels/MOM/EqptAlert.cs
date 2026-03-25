

namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// 设备报警
    /// </summary>
    public class EqptAlert : BaseRequest
    {
        public List<EqptAlert_AlertInfo> AlertInfo { get; set; }=new List<EqptAlert_AlertInfo>();

    }
    public class EqptAlert_AlertInfo
    {
        
        public string AlertCode { get; set; } = "";
        public string AlertReset { get; set; } = "";
        public string AlertDescription { get; set; } = "";
        public string AlertLevel { get; set; } = "";

        //public EqptAlert_AlertInfo(string alertReset, string alertLevel, string alertCode, string alertDescription)
        //{
        //    AlertCode = alertCode;
        //    AlertReset = alertReset;
        //    AlertDescription = alertDescription;
        //    AlertLevel = alertLevel;
        //}
    }
}
