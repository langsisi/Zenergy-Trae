using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WCFHelper;
using Zenergy.Core.Extensions;
using Zenergy.Core.Services.Implementations.LogService;
using Zenergy.Core.Services.Interfaces;
using static WCFHelper.WsWcfServiceClient;

namespace Zenergy.Core.WCFHelper
{
    public class WCFMESHelper : IDisposable
    {
        private readonly ILogService _logService;
        private WsWcfServiceClient _wsWcfServiceClient = null;
        private bool _disposed = false;

        static int iObSerialID = 0;
        /// <summary>
        /// 从ConnectedService.json文件中读取WCF服务地址
        /// </summary>
        /// <returns></returns>
        private static string GetServiceAddressFromConfig()
        {
            try
            {
                string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Connected Services", "WCFHelper", "ConnectedService.json");
                if (File.Exists(configPath))
                {
                    string jsonContent = File.ReadAllText(configPath);
                    dynamic config = JsonConvert.DeserializeObject(jsonContent);
                    if (config.ExtendedData.inputs != null && config.ExtendedData.inputs.Count > 0)
                    {
                        return config.ExtendedData.inputs[0];
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常但不影响程序运行，使用默认地址
                Console.WriteLine($"读取ConnectedService.json失败: {ex.Message}");
            }
            return null; // 返回null时使用默认地址
        }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logService"></param>
        public WCFMESHelper(ILogService logService)
        {
            _logService = logService;
            string serviceAddress = GetServiceAddressFromConfig();
            if (!string.IsNullOrEmpty(serviceAddress))
            {
                _wsWcfServiceClient = new WsWcfServiceClient(EndpointConfiguration.BasicHttpBinding_IWsWcfService, serviceAddress);
            }
            else
            {
                _wsWcfServiceClient = new WsWcfServiceClient();
            }
        }        

        /// <summary>
        /// 设备联机
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="EmployeeNo">联机请求人员工号</param>
        /// <param name="Password">人员密码</param>
        /// <param name="EquipmentModel">设备模式</param>
        /// <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool EqptRun(string Software, string EquipmentCode, string EmployeeNo, string Password, string EquipmentModel, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["EmployeeNo"] = EmployeeNo,
                ["Password"] = Password,
                ["EquipmentModel"] = EquipmentModel
            };
            return SendMessage("EqptRun", mRequest, ref sSend, ref sRespon, ref msg);
        }


        /// <summary>
        /// 心跳
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool EqptAlive(string Software, string EquipmentCode, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode
            };
            return SendMessage("EqptAlive", mRequest, ref sSend, ref sRespon, ref msg);
        }

        //3.设备状态
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="StatusCode">设备状态代码</param>
        /// <param name="ReasonCode">原因代码</param>
        /// <param name="Description">原因描述</param>
        ///  <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool EqptStatus(string Software, string EquipmentCode, string StatusCode,
            string ReasonCode, string Description,string sNowTime, ref string sSend, ref string sRespon, ref string msg)
        {
            if (string.IsNullOrEmpty(sNowTime))
            {
                sNowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }
            
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["StatusCode"] = StatusCode,
                ["ReasonCode"] = ReasonCode,
                ["Description"] = Description,
                ["StartDate"] = sNowTime
            };
            return SendMessage("EqptStatus", mRequest, ref sSend, ref sRespon, ref msg);
        }


        /// <summary>
        /// 设备报警On
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="AlertInfo">设备状态代码</param>
        /// <param name="AlertCode">设备报警信息</param>
        /// <param name="AlertReset">报警标识：复位==0/报警=1</param>
        /// <param name="AlertDescription">报警描述</param>
        /// <param name="AlertLevel">报警等级</param>
        /// <param name="PartCode">设备机构代码</param>
        /// <param name="ProductType">产品型号</param>
        /// <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool EqptAlert(
            string Software,
            string EquipmentCode,
            JArray jarrInfo,
            ref string sSend,
            ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["AlertInfo"] = jarrInfo
            };
            return SendMessage("EqptAlert", mRequest, ref sSend, ref sRespon, ref msg);
        }

        /// <summary>
        /// 入站检查
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="sCode">电池二维码</param>
        /// <param name="bRequest">是否请求A/B类型 </param>
        /// <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool CellInput(string Software, string EquipmentCode, string sCode, bool bRequest, ref string sSend, ref string sRespon, ref string msg)
        {
            JArray jArrayCode = new JArray();
            JObject jCode = new JObject
            {
                ["SerialNo"] = sCode,
                ["GetProductTypeFlag"] = bRequest
            };
            jArrayCode.Add(jCode);

            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["SerialNos"] = jArrayCode
            };
            return SendMessage("CellInput", mRequest, ref sSend, ref sRespon, ref msg, sCode);
        }


        /// <summary>
        /// 电芯出站
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="sCode">电芯二维码</param>
        /// <param name="ProductType">A\B类型</param>
        /// <param name="bCellResult">电池测试结果 bool ,true or false</param>
        /// <param name="sSerialID">流水号</param>
        /// <param name="sTestValueJARRAY">测试数据的json字符串</param>
        /// <param name="sSend">发送给MES的字符串</param>
        /// <param name="sRespon">MES返回的字符串</param>
        /// <returns></returns>
        public bool CellOutput(
            JObject mRequestCheckOut,
            string barcode,
            ref string sSend,
            ref string sRespon, ref string msg)
        {
            bool bRet = SendMessage("CellOutput", mRequestCheckOut, ref sSend, ref sRespon, ref msg, barcode, (response, result) =>
            {
                try
                {
                    JObject obj = JObject.Parse(response);
                    var resultFlag = obj["ResultFlag"].AsBool();
                    var momMessage = obj["MOMMessage"].AsString();                
                    string serialNo = string.Empty;
                    string SerialMessage = string.Empty;
                    bool Result = false;
                    try
                    {
                        var SerialNos = obj["SerialNos"].AsArray(new JArray());
                        foreach (var item in SerialNos)
                        {
                            JObject serialNoInfo = (JObject)item;
                            if (serialNoInfo["SerialNo"].AsString() == barcode)
                            {
                                serialNo = barcode;
                                SerialMessage = serialNoInfo["SerialMessage"].AsString();
                                Result = serialNoInfo["Result"].AsBool();
                                break;
                            }
                        }
                        return resultFlag && Result ? "1" : "0";
                    }
                    catch (Exception ex)
                    {
                        _logService.LogMomError($"调用MOM电芯出站，解析返回JSON数据异常，输出Json" + obj.ToString());
                    }
                }
                catch(Exception ex)
                {
                    _logService.LogMomError($"调用MOM电芯出站，解析返回JSON数据异常，输出Json" + response);
                }
                return null;
            });
            return bRet;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="lstOHA"></param>
        /// <param name="lstOHD"></param>
        /// <param name="lstSpec"></param>
        /// <param name="lstResult"></param>
        /// <param name="sPos"></param>
        /// <param name="lstAD"></param>
        /// <returns></returns>
        public string GetCellTestValJArray(
            List<KeyValuePair<string, string>> lstOHA,
            List<KeyValuePair<string, string>> lstOHD,
            List<string> lstSpec,
            List<string> lstResult,
            string sPos,
            List<KeyValuePair<string, string>> lstAD)
        {
            JArray jArray = new JArray();

            // 工位信息
            jArray.Add(CreateParameterObject("XRAY021", "工位", sPos, "1"));
            
            //A角阴阳级Overhang
            AddParameterRange(jArray, lstOHA, "XRAY", 22, 28, "A角阴阳极overhang");
            //D角阴阳级Overhang
            AddParameterRange(jArray, lstOHD, "XRAY", 72, 28, "D角阴阳极overhang");
            //阴阳极差
            AddADParameters(jArray, lstAD);
            //设定值最小最大值
            AddSpecParameters(jArray, lstSpec);
            //检测结果
            AddResultParameters(jArray, lstResult);

            return jArray.ToString();
        }

        /// <summary>
        /// 参数一致性校验
        /// </summary>
        /// <param name="Software">上位机软件名称</param>
        /// <param name="EquipmentCode">设备编号</param>
        /// <param name="EmployeeNo">联机请求人员工号</param>
        /// <param name="Password">人员密码</param>
        /// <param name="WipOrderNo">工单号</param>
        /// <param name="EquipmentModel">设备模式</param>
        /// <param name="lstPar">参数信息数组</param>
        /// <param name="sSend"></param>
        /// <param name="sRespon"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool ParameterCheck(string Software, string EquipmentCode, string EmployeeNo, string Password, string WipOrderNo, string EquipmentModel,
           JArray lstPar,
            ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["EmployeeNo"] = EmployeeNo,
                ["Password"] = Password,
                ["WipOrderNo"] = WipOrderNo,
                ["EquipmentModel"] = EquipmentModel,
                ["ParameterInfo"] = lstPar
            };
            return SendMessage("ParameterCheck", mRequest, ref sSend, ref sRespon, ref msg);
        }

        //材料上机  MaterialUpLoad
        public bool MaterialUpLoad(string Software, string EquipmentCode, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode
            };
            return SendMessage("MaterialUpLoad", mRequest, ref sSend, ref sRespon, ref msg);
        }

        //材料下机  MaterialDownLoad
        public bool MaterialDownLoad(string Software, string EquipmentCode,
           JArray jArrayCode,
            ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["MaterialInfo"] = jArrayCode
            };
            return SendMessage("MaterialDownLoad", mRequest, ref sSend, ref sRespon, ref msg);
        }

        public bool PartUpload(string Software, string EquipmentCode, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode
            };
            return SendMessage("PartUpLoad", mRequest, ref sSend, ref sRespon, ref msg);
        }

        public bool PartDownload(string Software, string EquipmentCode,JArray partArray, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["PartInfo"] = partArray
            };
            return SendMessage("PartDownLoad", mRequest, ref sSend, ref sRespon, ref msg);
        }

        /// <summary>
        /// 工单获取
        /// </summary>
        /// <param name="Software"></param>
        /// <param name="EquipmentCode"></param>
        /// <param name="sSend"></param>
        /// <param name="sRespon"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool WipOrderRequest(string Software, string EquipmentCode, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode
            };
            return SendMessage("WipOrderRequest", mRequest, ref sSend, ref sRespon, ref msg);
        }
        
        /// <summary>
        /// 工单绑定
        /// </summary>
        /// <param name="Software"></param>
        /// <param name="EquipmentCode"></param>
        /// <param name="sSend"></param>
        /// <param name="sRespon"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool EqptWipOrder(string Software, string EquipmentCode, string EmployeeNo, string WipOrderNo, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["Software"] = Software,
                ["EquipmentCode"] = EquipmentCode,
                ["EmployeeNo"] = EmployeeNo,
                ["WipOrderNo"] = WipOrderNo
            };
            return SendMessage("EqptWipOrder", mRequest, ref sSend, ref sRespon, ref msg);
        }
        
        /// <summary>
        /// 软件版本监测
        /// </summary>
        /// <param name="Software"></param>
        /// <param name="EquipmentCode"></param>
        /// <param name="sSend"></param>
        /// <param name="sRespon"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool DevVersionCheck(List<string>SoftwareInfo, string EquipmentCode, string ModuleName, string ModuleNo, string Version, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["EquipmentCode"] = EquipmentCode,
                ["SoftwareInfo"] = null,
                ["ModuleName"] = ModuleName,
                ["ModuleNo"] = ModuleNo,
                ["Version"] = Version
            };
            return SendMessage("DevVersionCheck", mRequest, ref sSend, ref sRespon, ref msg);
        }
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="Software"></param>
        /// <param name="EquipmentCode"></param>
        /// <param name="EmployeeNo"></param>
        /// <param name="sSend"></param>
        /// <param name="sRespon"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public bool LoginZYH(string Software, string EquipmentCode, string EmployeeNo, ref string sSend, ref string sRespon, ref string msg)
        {
            JObject mRequest = new JObject
            {
                ["EquipmentCode"] = EquipmentCode,
                ["SoftwareInfo"] = Software,
                ["EmployeeNo"] = EmployeeNo
            };
            return SendMessage("LoginZYH", mRequest, ref sSend, ref sRespon, ref msg);
        }

        public bool Test_RequestWCF(string commandID,ref string req,ref string resp,ref string msg,string desc="")
        {
            return SendMessage(commandID, req, ref req, ref resp, ref msg);
        }

        #region 私有方法

        /// <summary>
        /// 通用消息发送方法
        /// </summary>
        /// <param name="commandId">命令ID</param>
        /// <param name="request">请求对象</param>
        /// <param name="sSend">发送的字符串</param>
        /// <param name="sRespon">响应字符串</param>
        /// <param name="msg">消息</param>
        /// <param name="barcode">条码（可选）</param>
        /// <param name="resultParser">结果解析器（可选）</param>
        /// <returns>是否成功</returns>
        private bool SendMessage(string commandId, JObject request, ref string sSend, ref string sRespon, ref string msg, 
            string barcode = "", Func<string, bool, string> resultParser = null)
        {
            bool bRet = false;
            msg = string.Empty;
            MessageRequest mMsg = null;
            string resultStr = null;            
            try
            {
                string sData = request.ToString(Newtonsoft.Json.Formatting.None);
                sSend = sData;

                mMsg = new MessageRequest
                {
                    CommandId = commandId,
                    CommandRequestJson = sData,
                    MessageGuid = Guid.NewGuid()
                };
                
                MessageResponse rsp = _wsWcfServiceClient.SendMessageAsync(mMsg).GetAwaiter().GetResult();
                sRespon = rsp.CommandResponseJson.ToString();
                bRet = true;
                
                if (resultParser != null)
                {
                    resultStr = resultParser(sRespon, bRet);
                }
            }
            catch (Exception ex)
            {
                msg = ex.Message + ":" + ex.StackTrace;
                bRet = false;
            }
            
            WriteLog(commandId, bRet, sSend, sRespon, msg, barcode, resultStr);
            return bRet;
        }

        /// <summary>
        /// 发送原始JSON字符串消息
        /// </summary>
        private bool SendMessage(string commandId, string requestJson, ref string sSend, ref string sRespon, ref string msg)
        {
            bool bRet = false;
            msg = string.Empty;
            MessageRequest mMsg = null;
            
            try
            {
                mMsg = new MessageRequest
                {
                    CommandId = commandId,
                    CommandRequestJson = requestJson,
                    MessageGuid = Guid.NewGuid()
                };
                
                MessageResponse rsp = _wsWcfServiceClient.SendMessageAsync(mMsg).GetAwaiter().GetResult();
                sRespon = rsp.CommandResponseJson.ToString();
                bRet = true;
            }
            catch (Exception ex)
            {
                msg = ex.Message + ":" + ex.StackTrace;
                bRet = false;
            }
            
            return bRet;
        }

        /// <summary>
        /// 创建参数对象
        /// </summary>
        private JObject CreateParameterObject(string code, string desc, string value, string result)
        {
            return new JObject
            {
                ["ParamterCode"] = code,
                ["ParameterDesc"] = desc,
                ["Value"] = value,
                ["ParameterResult"] = result
            };
        }

        /// <summary>
        /// 添加参数范围
        /// </summary>
        private void AddParameterRange(JArray jArray, List<KeyValuePair<string, string>> lstVal, string sParHead, int iFirstId, int iCount, string sDsc)
        {
            for (int i = 0; i < iCount && i < lstVal.Count; i++)
            {
                int iHead = i + iFirstId;
                string sPName = $"{sParHead}{iHead.ToString().PadLeft(3, '0')}";
                string sDescrib = $"{sDsc}{i + 1}";

                jArray.Add(CreateParameterObject(sPName, sDescrib, lstVal[i].Key, lstVal[i].Value));
            }
        }

        /// <summary>
        /// 添加AD参数
        /// </summary>
        private void AddADParameters(JArray jArray, List<KeyValuePair<string, string>> lstVal)
        {
            List<string> lsDes = new List<string>() {
                "阴极极差1", "阳极极差1",
                "阴极极差2", "阳极极差2",
                "阴极极差3", "阳极极差3",
                "阴极极差4", "阳极极差4"
            };

            for (int i = 0; i < 8 && i < lstVal.Count; i++)
            {
                string sParName = $"XRAY{(215 + i).ToString().PadLeft(3, '0')}";
                jArray.Add(CreateParameterObject(sParName, lsDes[i], lstVal[i].Key, lstVal[i].Value));
            }
        }

        /// <summary>
        /// 添加规格参数
        /// </summary>
        private void AddSpecParameters(JArray jArray, List<string> lstPar)
        {
            List<string> lsDes = new List<string>() {
                "设定最大值1", "设定最小值1",
                "设定最大值2", "设定最小值2",
                "设定最大值3", "设定最小值3",
                "设定最大值4", "设定最小值4"
            };

            for (int i = 0; i < 8 && i < lstPar.Count; i++)
            {
                string sParName = $"XRAY{(5 + i).ToString().PadLeft(3, '0')}";
                jArray.Add(CreateParameterObject(sParName, lsDes[i], lstPar[i], "1"));
            }
        }

        /// <summary>
        /// 添加结果参数
        /// </summary>
        private void AddResultParameters(JArray jArray, List<string> lstPar)
        {
            List<string> lsDes = new List<string>() {
                "XRAY检测结果1", "XRAY检测结果2",
                "XRAY检测结果3", "XRAY检测结果4"
            };

            for (int i = 0; i < 4 && i < lstPar.Count; i++)
            {
                string sParName = $"XRAY{(17 + i).ToString().PadLeft(3, '0')}";
                jArray.Add(CreateParameterObject(sParName, lsDes[i], lstPar[i], "1"));
            }
        }

        //最后一个参数，直接输出MOM返回结果
        public void WriteLog(string commandID,bool result, string req_str, string res_str, string err_str,string barcode="",string resultstr="")
        {
            try
            {
                JObject log = new JObject
                {
                    ["time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ["barcode"] = barcode,
                    ["commandID"] = commandID,
                    ["result"] = result ? "成功" : "失败",
                    ["request"] = req_str,
                    ["response"] = res_str,
                    ["errMsg"] = err_str,
                    ["ResultFlag"] = false,
                    ["MOMMessage"] = ""
                };

                try
                {
                    if (!string.IsNullOrEmpty(res_str))
                    {
                        JObject resObj = JObject.Parse(res_str);
                        if (!string.IsNullOrEmpty(resultstr))
                        {
                            log["ResultFlag"] = resultstr == "1";
                        }
                        else
                        {
                            log["ResultFlag"] = resObj["ResultFlag"].AsBool();
                        }
                        log["MOMMessage"] = resObj["MOMMessage"].AsString();
                    }
                }
                catch (Exception ex)
                {
                    _logService.LogMomError($"解析MOM-{commandID}结果发生异常," + ex.Message + ex.StackTrace);
                }

                _logService.LogMom(log.ToString());
            }
            catch (Exception ex)
            {
                _logService.LogMomError("写入MES日志失败", ex);
            }
        }

        #endregion

        #region IDisposable 实现

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // 释放托管资源
                    if (_wsWcfServiceClient != null)
                    {
                        try
                        {
                            _wsWcfServiceClient.Close();
                        }
                        catch
                        {
                            _wsWcfServiceClient.Abort();
                        }
                        finally
                        {
                            _wsWcfServiceClient = null;
                        }
                    }
                }
                // 释放非托管资源
                _disposed = true;
            }
        }

        ~WCFMESHelper()
        {
            Dispose(false);
        }

        #endregion
    }
}
