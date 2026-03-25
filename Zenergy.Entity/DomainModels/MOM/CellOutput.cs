namespace Zenergy.Entity.MOM
{
    /// <summary>
    /// 电芯出站请求
    /// </summary>
    public class CellOutput : BaseRequest
    {
        public List<CellOutput_SerialNos> SerialNos { get; set; } = new List<CellOutput_SerialNos>();/*电芯组*/
    }
    public class CellOutput_SerialNos
    {
        public string SerialNo { get; set; } = "";/*电芯号*/
        public string ProductType { get; set; } = "";/*AB电芯标识*/
        public bool PassFlag { get; set; } = false;/*电芯标记(OK/NG)*/
        public List<CellOutput_SerialNos_PartInfo> PartInfo { get; set; } = new List<CellOutput_SerialNos_PartInfo>();/*零部件组*/
        public List<CellOutput_SerialNos_MaterialInfo> MaterialInfo { get; set; } = new List<CellOutput_SerialNos_MaterialInfo>();/*物料组*/
        public List<CellOutput_SerialNos_Parameters> Parameters { get; set; } = new List<CellOutput_SerialNos_Parameters>();/*参数组*/
    }
    public class CellOutput_SerialNos_PartInfo
    {
        public string PartNO { get; set; } = "";/*零部件流水号(唯一码)*/
        public string Location { get; set; } = "";/*零部件安装位置*/
        public int Lifetime { get; set; } = 0;/*零部件消耗寿命*/
    }
    public class CellOutput_SerialNos_MaterialInfo
    {
        public string LabelNo { get; set; } = "";/*物料流水号(标签号)*/
        public string Quantity { get; set; } = "";/*已消耗的物料数量*/
    }
    public class CellOutput_SerialNos_Parameters
    {
        public string ParamterCode { get; set; } = "";/*参数编码*/
        public string ParameterDesc { get; set; } = "";/*参数描述*/
        public string Value { get; set; } = "";/*实际值*/
        public string UpperLimit { get; set; } = "";/*上限*/
        public string LowerLomit { get; set; } = "";/*下限*/
        public string TargetValue { get; set; } = "";/*目标值*/
        public string ParameterResult { get; set; } = "";/*结果(其中“FALSE/0/NG”代表“异常”，“OK/1”代表“正常”)*/
    }

    public class CellOutput_Response : BaseResponse
    {
        public List<CellOutput_SerialNos_Response> SerialNos { get; set; } = new List<CellOutput_SerialNos_Response>();/*电芯组*/
    }
    public class CellOutput_SerialNos_Response : BaseResponse
    {
        public string SerialNo { get; set; } = "";/*电芯号*/
        public bool Result { get; set; } = false;/*结果*/
        public string SerialMessage { get; set; } = "";/*电芯信息*/

    }

}
