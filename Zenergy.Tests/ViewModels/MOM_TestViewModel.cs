using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Zenergy.Core.Presentation;
using Zenergy.Core.Services.Implementations.LogService;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.WCFHelper;

namespace Zenergy.Tests.ViewModels
{
    public class MOM_TestViewModel : ViewModel
    {
        private WCFMESHelper _wcfHelper;
        private InterfaceModel _selectedInterface;
        private string _responseResult = "";
        private string _logInfo = "";

        public MOM_TestViewModel(ILogService logService)
        {
            _wcfHelper = new WCFMESHelper(logService);
            InitializeInterfaces();
            TestCommand = new AsyncRelayCommand(TestCommandExecute, CanTestCommandExecute);
            ClearCommand = new RelayCommand(ClearCommandExecute);
        }

        public List<InterfaceModel> AvailableInterfaces { get; set; } = new List<InterfaceModel>();

        public InterfaceModel SelectedInterface
        {
            get { return _selectedInterface; }
            set
            {
                _selectedInterface = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanTest));
            }
        }
        
        public string ResponseResult
        {
            get { return _responseResult; }
            set
            {
                if (SetProperty(ref _responseResult, value))
                {
                    OnPropertyChanged(nameof(CanTest));
                }
            }
        }

        public string LogInfo
        {
            get { return _logInfo; }
            set
            {
                if (SetProperty(ref _logInfo, value))
                {
                    OnPropertyChanged(nameof(CanTest));
                }
            }
        }

        public bool CanTest
        {
            get { return SelectedInterface != null; }
        }

        public ICommand TestCommand { get; set; }
        public ICommand ClearCommand { get; set; }

        private void InitializeInterfaces()
        {
            AvailableInterfaces = new List<InterfaceModel>
            {
                new InterfaceModel
                {
                    Name = "EqptRun",
                    Description = "设备运行",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "EmployeeNo", Description = "员工编号", Value = "" },
                        new ParameterModel { Name = "Password", Description = "密码", Value = "" },
                        new ParameterModel { Name = "EquipmentModel", Description = "设备型号", Value = "" }
                    },
                    Execute = ExecuteEqptRun
                },
                new InterfaceModel
                {
                    Name = "EqptAlive",
                    Description = "设备存活",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" }
                    },
                    Execute = ExecuteEqptAlive
                },
                new InterfaceModel
                {
                    Name = "EqptStatus",
                    Description = "设备状态",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "StatusCode", Description = "状态码", Value = "" },
                        new ParameterModel { Name = "ReasonCode", Description = "原因码", Value = "" },
                        new ParameterModel { Name = "Description", Description = "描述", Value = "" },
                        new ParameterModel { Name = "sNowTime", Description = "时间", Value = "" }
                    },
                    Execute = ExecuteEqptStatus
                },
                new InterfaceModel
                {
                    Name = "EqptAlert",
                    Description = "设备告警",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "AlertCode", Description = "告警码", Value = "" },
                        new ParameterModel { Name = "AlertInfo", Description = "告警信息", Value = "" }
                    },
                    Execute = ExecuteEqptAlert
                },
                new InterfaceModel
                {
                    Name = "CellInput",
                    Description = "电芯入站",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "sCode", Description = "电芯二维码", Value = "" },
                        new ParameterModel { Name = "bRequest", Description = "请求类型", Value = "true" }
                    },
                    Execute = ExecuteCellInput
                },
                new InterfaceModel
                {
                    Name = "CellOutput",
                    Description = "电芯出站",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "barcode", Description = "电芯二维码", Value = "" }
                    },
                    Execute = ExecuteCellOutput
                },
                new InterfaceModel
                {
                    Name = "ParameterCheck",
                    Description = "参数检查",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "EmployeeNo", Description = "员工编号", Value = "" },
                        new ParameterModel { Name = "Password", Description = "密码", Value = "" },
                        new ParameterModel { Name = "WipOrderNo", Description = "工单号", Value = "" },
                        new ParameterModel { Name = "EquipmentModel", Description = "设备型号", Value = "" }
                    },
                    Execute = ExecuteParameterCheck
                },
                new InterfaceModel
                {
                    Name = "MaterialUpLoad",
                    Description = "材料上机",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" }
                    },
                    Execute = ExecuteMaterialUpLoad
                },
                new InterfaceModel
                {
                    Name = "MaterialDownLoad",
                    Description = "材料下机",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" }
                    },
                    Execute = ExecuteMaterialDownLoad
                },
                new InterfaceModel
                {
                    Name = "WipOrderRequest",
                    Description = "工单请求",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" }
                    },
                    Execute = ExecuteWipOrderRequest
                },
                new InterfaceModel
                {
                    Name = "LoginZYH",
                    Description = "员工登录",
                    Parameters = new List<ParameterModel>
                    {
                        new ParameterModel { Name = "Software", Description = "上位机软件名称", Value = "Zenergy" },
                        new ParameterModel { Name = "EquipmentCode", Description = "设备编号", Value = "TEST001" },
                        new ParameterModel { Name = "EmployeeNo", Description = "员工编号", Value = "" }
                    },
                    Execute = ExecuteLoginZYH
                }
            };
        }

        private async Task ExecuteEqptRun(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string employeeNo = GetParamValue(parameters, "EmployeeNo");
                string password = GetParamValue(parameters, "Password");
                string equipmentModel = GetParamValue(parameters, "EquipmentModel");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.EqptRun(software, equipmentCode, employeeNo, password, equipmentModel, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteEqptAlive(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.EqptAlive(software, equipmentCode, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteEqptStatus(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string statusCode = GetParamValue(parameters, "StatusCode");
                string reasonCode = GetParamValue(parameters, "ReasonCode");
                string description = GetParamValue(parameters, "Description");
                string sNowTime = GetParamValue(parameters, "sNowTime");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.EqptStatus(software, equipmentCode, statusCode, reasonCode, description, sNowTime, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteEqptAlert(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string alertCode = GetParamValue(parameters, "AlertCode");
                string alertInfo = GetParamValue(parameters, "AlertInfo");

                JArray jarrInfo = new JArray();
                JObject alertObj = new JObject
                {
                    ["AlertCode"] = alertCode,
                    ["AlertInfo"] = alertInfo
                };
                jarrInfo.Add(alertObj);

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.EqptAlert(software, equipmentCode, jarrInfo, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteCellInput(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string sCode = GetParamValue(parameters, "sCode");
                bool bRequest = bool.TryParse(GetParamValue(parameters, "bRequest"), out var b) && b;

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.CellInput(software, equipmentCode, sCode, bRequest, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteCellOutput(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string barcode = GetParamValue(parameters, "barcode");

                JObject mRequestCheckOut = new JObject
                {
                    ["Software"] = software,
                    ["EquipmentCode"] = equipmentCode,
                    ["SerialNos"] = new JArray { barcode }
                };

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.CellOutput(mRequestCheckOut, barcode, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteParameterCheck(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string employeeNo = GetParamValue(parameters, "EmployeeNo");
                string password = GetParamValue(parameters, "Password");
                string wipOrderNo = GetParamValue(parameters, "WipOrderNo");
                string equipmentModel = GetParamValue(parameters, "EquipmentModel");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.ParameterCheck(software, equipmentCode, employeeNo, password, wipOrderNo, equipmentModel, new JArray(), ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteMaterialUpLoad(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.MaterialUpLoad(software, equipmentCode, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteMaterialDownLoad(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.MaterialDownLoad(software, equipmentCode, new JArray(), ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteWipOrderRequest(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.WipOrderRequest(software, equipmentCode, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private async Task ExecuteLoginZYH(Dictionary<string, string> parameters)
        {
            await Task.Run(() =>
            {
                string software = GetParamValue(parameters, "Software");
                string equipmentCode = GetParamValue(parameters, "EquipmentCode");
                string employeeNo = GetParamValue(parameters, "EmployeeNo");

                string sSend = "", sRespon = "", msg = "";
                bool result = _wcfHelper.LoginZYH(software, equipmentCode, employeeNo, ref sSend, ref sRespon, ref msg);

                ResponseResult = sRespon;
                LogInfo = $"调用结果: {result}\n消息: {msg}\n请求: {sSend}";
            });
        }

        private string GetParamValue(Dictionary<string, string> parameters, string key)
        {
            return parameters.ContainsKey(key) ? parameters[key] : "";
        }

        private async Task TestCommandExecute(object parameter)
        {
            if (SelectedInterface == null) return;

            var parameters = SelectedInterface.Parameters.ToDictionary(p => p.Name, p => p.Value);
            await SelectedInterface.Execute(parameters);
        }

        private bool CanTestCommandExecute(object parameter)
        {
            return SelectedInterface != null;
        }

        private void ClearCommandExecute(object parameter)
        {
            ResponseResult = "";
            LogInfo = "";
            if (SelectedInterface != null)
            {
                foreach (var param in SelectedInterface.Parameters)
                {
                    param.Value = "";
                }
            }
        }
    }

    public class InterfaceModel
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public List<ParameterModel> Parameters { get; set; } = new List<ParameterModel>();
        public Func<Dictionary<string, string>, Task> Execute { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Description}";
        }
    }

    public class ParameterModel : INotifyPropertyChanged
    {
        private string _value = "";

        public string Name { get; set; } = "";
        public string Description { get; set; } = "";

        public string Value
        {
            get { return _value; }
            set
            {
                _value = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }
    }

    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<object, Task> _execute;
        private readonly Func<object, bool> _canExecute;
        private bool _isExecuting;

        public AsyncRelayCommand(Func<object, Task> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return !_isExecuting && (_canExecute == null || _canExecute(parameter));
        }

        public async void Execute(object parameter)
        {
            if (!CanExecute(parameter)) return;

            try
            {
                _isExecuting = true;
                await _execute(parameter);
            }
            finally
            {
                _isExecuting = false;
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }
}