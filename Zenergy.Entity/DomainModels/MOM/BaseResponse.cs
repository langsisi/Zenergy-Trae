namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// 响应基类
    /// </summary>
    public class BaseResponse
    {
        public bool ResultFlag { get; set; } = false;/*结果*/
        public string MOMMessage { get; set; } = "";/*消息*/
    }
}
