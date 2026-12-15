using Google.Protobuf.Compiler;
using JshRCSWebApi.Infrastructure;
using JshRCSWebApi.Infrastructure.Domain.DTO;
using JshRCSWebApi.Service.DeviceInfo;
using JshRCSWebApi.SqlSugarDB.Model;
using JshRCSWebApi.Util.FileHelper;
using JshWMSWeb.Util.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Models;
using Newtonsoft.Json;
using ServiceStack;
using ServiceStack.Text;
using SqlSugar;
using SqlSugar.DistributedSystem.Snowflake;
using SqlSugar.IOC;
using SqlSugar.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static ServiceStack.LicenseUtils;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Linq;
using JshRCSWebApi.Util.ApiHelper;


namespace JshRCSWebApi.ServiceImpl.DeviceInfoManage
{

    public class DeviceInfoImpl : DeviceService
    {
        private readonly Repository<dynamic> _repository;
        public DeviceInfoImpl(Repository<dynamic> repository)
        {
            _repository = repository;
        }
        SaveMesLog saveLog = new SaveMesLog();
        public ApiResult UpdateAlarmInfoByDts(DeviceAlarmByDtsDTO deviceAlarmByDtsDTO)
        {
            ApiCallLogger.LogApiCall("UpdateAlarmInfoByDts", deviceAlarmByDtsDTO, "");

            if (deviceAlarmByDtsDTO == null)
                return ApiResult.Error("传入的设备报警信息（DTS）参数不能为空！");
            if (string.IsNullOrEmpty(deviceAlarmByDtsDTO.deviceName))
                return ApiResult.Error("设备名不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmByDtsDTO.storageCode))
                return ApiResult.Error("storageCode不能为空，请检查传入的参数！");
            if (deviceAlarmByDtsDTO.alarmType == null)
                return ApiResult.Error("报警类型不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmByDtsDTO.alarmInfo))
                return ApiResult.Error("报警信息不能为空，请检查传入的参数！");
            if (deviceAlarmByDtsDTO.uploadDatetime == null)
                return ApiResult.Error("上传时间不能为空！");
            if (string.IsNullOrEmpty(deviceAlarmByDtsDTO.side)
                || (!deviceAlarmByDtsDTO.side.Contains("A") && !deviceAlarmByDtsDTO.side.Contains("B")))
                return ApiResult.Error($"未识别到面：{deviceAlarmByDtsDTO.side}");

            try
            {
                // 报警类型映射
                var alarm = _repository.Select<sysfirealarmtypetable>()
                 .Where(type => deviceAlarmByDtsDTO.alarmType.Contains(type.alarmdescription))
                 .ToList() 
                 .FirstOrDefault();
                if (alarm == null)
                    return ApiResult.Error($"未找到报警类型对应的关系：{deviceAlarmByDtsDTO.alarmType}");

                string uniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;

                // 通知调度避让参数
                var avoidParams = new Dictionary<string, object>
                {
                    { "UniqueCoding", uniqueCoding },
                    { "SLCodeList", new List<string> { deviceAlarmByDtsDTO.storageCode } }
                };

                // 通知调度弹窗参数
                string ftpName = deviceAlarmByDtsDTO.side.Contains("A") ? "FTS_A" : "FTS_B";
                string sideTitle = deviceAlarmByDtsDTO.side.Contains("A") ? "A面DTS系统故障" : "B面DTS系统故障";
                var popupParams = new Dictionary<string, object>
                {
                    { "UniqueCoding", uniqueCoding },
                    { "Title", sideTitle },
                    { "Context", deviceAlarmByDtsDTO.storageCode },
                    { "AlarmType", alarm.alarmtype },
                    { "UpdateTime", deviceAlarmByDtsDTO.uploadDatetime }
                };

                string popupResult = ExternalAPI.ExternalPost(ftpName, "UpAlarmMsgOfDTS", popupParams);
                ApiCallLogger.LogApiCall("UpAlarmMsgOfDTS接口", popupParams, popupResult);
                saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                    string.Join("_", popupParams.Select(a => a.Key + ":" + a.Value)),
                    popupResult);

                string avoidResult = ExternalAPI.ExternalPost(ftpName, "UpdateNeedleBedSmokeOfSLs", avoidParams);
                ApiCallLogger.LogApiCall("UpdateNeedleBedSmokeOfSLs接口", avoidParams, avoidResult);
                saveLog.saveMesLog("通知调度避让UpdateNeedleBedSmokeOfSLs",
                    string.Join("_", avoidParams.Select(a => a.Key + ":" + a.Value)),
                    avoidResult);

                // 解析外部接口返回
                ApiResult popupApiResult = TryParseApiResult(popupResult);
                if (popupApiResult == null)
                    return ApiResult.Error($"UpAlarmMsgOfDTS返回结果解析失败：{popupResult}");
                if (popupApiResult.code != 200)
                    return ApiResult.Error(popupApiResult.msg);

                ApiResult avoidApiResult = TryParseApiResult(avoidResult);
                if (avoidApiResult == null)
                    return ApiResult.Error($"UpdateNeedleBedSmokeOfSLs返回结果解析失败：{avoidResult}");
                if (avoidApiResult.code != 200)
                    return ApiResult.Error(avoidApiResult.msg);

                // 落库
                int groupCount = _repository.Add(new Sysfirealarminfo()
                {
                    deviceName = deviceAlarmByDtsDTO.deviceName,
                    storageCode = deviceAlarmByDtsDTO.storageCode,
                    alarmType = deviceAlarmByDtsDTO.alarmType,
                    alarmInfo = deviceAlarmByDtsDTO.alarmInfo,
                    side = deviceAlarmByDtsDTO.side,
                    resource = deviceAlarmByDtsDTO.resource,
                    uploadDatetime = deviceAlarmByDtsDTO.uploadDatetime,
                    RecordDatetime = DateTime.Now,
                });
                saveLog.saveMesLog(
                "更新报警信息UpdataAlarmInfoByDts",
                $"device:{deviceAlarmByDtsDTO.deviceName}_storageCode:{deviceAlarmByDtsDTO.storageCode}_alarmInfo:{deviceAlarmByDtsDTO.alarmInfo}_alarmType:{deviceAlarmByDtsDTO.alarmType}",
                "更新成功");

                return groupCount > 0
                    ? ApiResult.Success("更新报警信息_DTS成功！")
                    : ApiResult.Error("更新报警信息_DTS失败,更新数据库失败！");
            }
            catch (Exception ex)
            {
                return ApiResult.Error($"更新报警信息_DTS出现异常，异常信息：{ex.Message}");
            }
        }
        public ApiResult UpdateAlarmInfoBySmoke(DeviceAlarmBySmokeDTO deviceAlarmBySmokeDTO)
        {
            ApiCallLogger.LogApiCall("UpdataAlarmInfoBySmoke", deviceAlarmBySmokeDTO, "");

            if (deviceAlarmBySmokeDTO == null)
                return ApiResult.Error("传入的设备报警信息（烟感）参数不能为空！");
            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.deviceName))
                return ApiResult.Error("设备名不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.storageCode))
                return ApiResult.Error("烟感代码不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.alarmType))
                return ApiResult.Error("报警类型不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.alarmInfo))
                return ApiResult.Error("报警信息不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.uploadDatetime))
                return ApiResult.Error("上传时间不能为空！");

            if (!DateTime.TryParse(deviceAlarmBySmokeDTO.uploadDatetime, out var uploadDatetime))
                return ApiResult.Error($"上传时间格式不正确，无法解析：{deviceAlarmBySmokeDTO.uploadDatetime}");

            if (string.IsNullOrEmpty(deviceAlarmBySmokeDTO.side))
                return ApiResult.Error("设备面（side）不能为空，请检查传入的参数！");

            try
            {
                // 取面号
                var storagemap = _repository.Select<sysstoragemaptable>()
                    .Where(st => st.somkecode == deviceAlarmBySmokeDTO.storageCode)
                    .Select(st => new StorageMapDTO { Description = st.Description })
                    .ToList();
                int des = 0;
                foreach (var dto in storagemap)
                {
                    if (!int.TryParse(dto.Description, out des))
                        return ApiResult.Error($"存储位映射的 Description 不是有效数字：{dto.Description}");
                }

                // 报警类型映射
                var alarm = _repository.Select<sysfirealarmtypetable>()
                    .Where(type => type.alarmdescription != null
                                && deviceAlarmBySmokeDTO.alarmType.Contains(type.alarmdescription))
                    .ToList()
                    .FirstOrDefault();
                if (alarm == null)
                    return ApiResult.Error($"未找到报警类型对应的关系：{deviceAlarmBySmokeDTO.alarmType}");

                string uniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;
                string popupResult;
                string avoidResult = null;

                if (des == 64 || des == 63)
                {
                    // 仅通知调度弹窗（不通知避让）
                    bool isA = des == 64;
                    string ftpName = isA ? "FTS_A" : "FTS_B";
                    var popupParams = new Dictionary<string, object>
            {
                { "UniqueCoding", uniqueCoding },
                { "Title", isA ? "A面烟感系统故障" : "B面烟感系统故障" },
                { "Context", deviceAlarmBySmokeDTO.storageCode },
                { "AlarmType", deviceAlarmBySmokeDTO.alarmType },
                { "UpdateTime", deviceAlarmBySmokeDTO.uploadDatetime }
            };
                    popupResult = ExternalAPI.ExternalPost(ftpName, "UpAlarmMsgOfDTS", popupParams);
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                        string.Join("_", popupParams.Select(a => a.Key + ":" + a.Value)),
                        popupResult);
                }
                else
                {
                    // 按 side 通知调度弹窗 + 通知调度避让
                    bool isA = deviceAlarmBySmokeDTO.side.Contains("A");
                    if (!isA && !deviceAlarmBySmokeDTO.side.Contains("B"))
                        return ApiResult.Error($"未识别到面：{deviceAlarmBySmokeDTO.side}");

                    string ftpName = isA ? "FTS_A" : "FTS_B";
                    var popupParams = new Dictionary<string, object>
            {
                { "UniqueCoding", uniqueCoding },
                { "Title", isA ? "A面烟感系统故障" : "B面烟感系统故障" },
                { "Context", deviceAlarmBySmokeDTO.storageCode },
                { "AlarmType", alarm.alarmtype },
                { "UpdateTime", deviceAlarmBySmokeDTO.uploadDatetime }
            };
                    popupResult = ExternalAPI.ExternalPost(ftpName, "UpAlarmMsgOfDTS", popupParams);
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                        string.Join("_", popupParams.Select(a => a.Key + ":" + a.Value)),
                        popupResult);

                    var avoidParams = new Dictionary<string, object>
            {
                { "UniqueCoding", uniqueCoding },
                { "SLCodeList", new List<string> { deviceAlarmBySmokeDTO.storageCode } }
            };
                    avoidResult = ExternalAPI.ExternalPost(ftpName, "UpdateNeedleBedSmokeOfSLs", avoidParams);
                    saveLog.saveMesLog("通知调度避让UpdateNeedleBedSmokeOfSLs",
                        string.Join("_", avoidParams.Select(a => a.Key + ":" + a.Value)),
                        avoidResult);
                }

                // 解析外部接口返回
                var popupApiResult = TryParseApiResult(popupResult);
                if (popupApiResult == null)
                    return ApiResult.Error($"UpAlarmMsgOfDTS返回结果解析失败：{popupResult}");
                if (popupApiResult.code != 200)
                    return ApiResult.Error(popupApiResult.msg);

                if (avoidResult != null)
                {
                    var avoidApiResult = TryParseApiResult(avoidResult);
                    if (avoidApiResult == null)
                        return ApiResult.Error($"UpdateNeedleBedSmokeOfSLs返回结果解析失败：{avoidResult}");
                    if (avoidApiResult.code != 200)
                        return ApiResult.Error(avoidApiResult.msg);
                }

                // 落库
                int groupCount = _repository.Add(new Sysfirealarminfo()
                {
                    deviceName = deviceAlarmBySmokeDTO.deviceName,
                    storageCode = deviceAlarmBySmokeDTO.storageCode,
                    alarmType = deviceAlarmBySmokeDTO.alarmType,
                    alarmInfo = deviceAlarmBySmokeDTO.alarmInfo,
                    side = deviceAlarmBySmokeDTO.side,
                    resource = deviceAlarmBySmokeDTO.resource,
                    uploadDatetime = uploadDatetime,
                    RecordDatetime = DateTime.Now,
                });
                saveLog.saveMesLog("更新烟感报警信息UpdataAlarmInfoBySmoke",
                    $"storageCode={deviceAlarmBySmokeDTO.storageCode},alarmInfo={deviceAlarmBySmokeDTO.alarmInfo}",
                    groupCount.ToString());

                return groupCount > 0
                    ? ApiResult.Success("更新报警信息_烟感成功！")
                    : ApiResult.Error("更新报警信息_烟感失败,更新数据库失败！");
            }
            catch (Exception ex)
            {
                return ApiResult.Error($"更新报警信息_烟感失败，异常信息:{ex.Message}");
            }
        }
        public ApiResult UpdateAlarmInfoBySmoke2(DeviceAlarmBySmoke2DTO deviceAlarmBySmoke2DTO)
        {
            ApiCallLogger.LogApiCall("UpdataAlarmInfoBySmoke2", deviceAlarmBySmoke2DTO, "");

            if (deviceAlarmBySmoke2DTO == null)
                return ApiResult.Error("传入的设备报警信息（烟感）参数不能为空！");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.deviceName))
                return ApiResult.Error("设备名不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.somkeCode))
                return ApiResult.Error("烟感代码不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.alarmType))
                return ApiResult.Error("报警类型不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.alarmInfo))
                return ApiResult.Error("报警信息不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.uploadDatetime))
                return ApiResult.Error("上传时间不能为空！");
            if (!DateTime.TryParse(deviceAlarmBySmoke2DTO.uploadDatetime, out var uploadDatetime))
                return ApiResult.Error($"上传时间格式不正确：{deviceAlarmBySmoke2DTO.uploadDatetime}");
            if (string.IsNullOrEmpty(deviceAlarmBySmoke2DTO.side))
                return ApiResult.Error("设备面（side）不能为空，请检查传入的参数！");

            try
            {
                var storagemap = _repository.Select<sysstoragemaptable>()
                    .Where(st => st.somkecode == deviceAlarmBySmoke2DTO.somkeCode)
                    .Select(st => new StorageMapDTO { Description = st.Description })
                    .ToList();

                if (storagemap.Count == 0)
                    return ApiResult.Error($"未找到烟感代码对应的映射关系：{deviceAlarmBySmoke2DTO.somkeCode}");

                int des = 0;
                foreach (var dto in storagemap)
                {
                    if (!int.TryParse(dto.Description, out des))
                        return ApiResult.Error($"存储位映射的 Description 不是有效数字：{dto.Description}");
                }

                var storagelist = _repository.Select<sysstoragetemperature>()
                    .Where(st => st.StoGroup == des.ToString())
                    .Select(st => st.StorageCode)
                    .ToList();

                if (storagelist.Count == 0)
                    return ApiResult.Error($"未找到分组 {des} 对应的库位列表");

                var alarm = _repository.Select<sysfirealarmtypetable>()
                    .Where(type => type.alarmdescription != null
                                && deviceAlarmBySmoke2DTO.alarmType.Contains(type.alarmdescription))
                    .ToList()
                    .FirstOrDefault();

                if (alarm == null)
                    return ApiResult.Error($"未找到报警类型对应的关系：{deviceAlarmBySmoke2DTO.alarmType}");

                string uniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;

                bool isA = deviceAlarmBySmoke2DTO.side.Contains("A");
                if (!isA && !deviceAlarmBySmoke2DTO.side.Contains("B"))
                    return ApiResult.Error($"未识别到面：{deviceAlarmBySmoke2DTO.side}");

                string ftpName = isA ? "FTS_A" : "FTS_B";
                string sideTitle = isA ? "A面烟感系统故障" : "B面烟感系统故障";

                // 通知调度避让参数
                var avoidParams = new Dictionary<string, object>
                {
                    { "UniqueCoding", uniqueCoding },
                    { "SLCodeList", storagelist }
                };

                // 通知调度弹窗参数
                var popupParams = new Dictionary<string, object>
                {
                    { "UniqueCoding", uniqueCoding },
                    { "Title", sideTitle },
                    { "Context", deviceAlarmBySmoke2DTO.somkeCode },
                    { "AlarmType", alarm.alarmtype },
                    { "UpdateTime", deviceAlarmBySmoke2DTO.uploadDatetime }
                };

                string popupResult = ExternalAPI.ExternalPost(ftpName, "UpAlarmMsgOfDTS", popupParams);
                ApiCallLogger.LogApiCall("UpAlarmMsgOfDTS接口", popupParams, popupResult);
                saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                    string.Join("_", popupParams.Select(a => a.Key + ":" + a.Value)),
                    popupResult);

                string avoidResult = ExternalAPI.ExternalPost(ftpName, "UpdateNeedleBedSmokeOfSLs", avoidParams);
                ApiCallLogger.LogApiCall("UpdateNeedleBedSmokeOfSLs接口", avoidParams, avoidResult);
                saveLog.saveMesLog("通知调度避让UpdateNeedleBedSmokeOfSLs",
                    string.Join("_", avoidParams.Select(a => a.Key + ":" + a.Value)),
                    avoidResult);

                var popupApiResult = TryParseApiResult(popupResult);
                if (popupApiResult == null)
                    return ApiResult.Error($"UpAlarmMsgOfDTS返回结果解析失败：{popupResult}");
                if (popupApiResult.code != 200)
                    return ApiResult.Error(popupApiResult.msg);

                var avoidApiResult = TryParseApiResult(avoidResult);
                if (avoidApiResult == null)
                    return ApiResult.Error($"UpdateNeedleBedSmokeOfSLs返回结果解析失败：{avoidResult}");
                if (avoidApiResult.code != 200)
                    return ApiResult.Error(avoidApiResult.msg);

                string Listresult = string.Join(",", storagelist);
                int groupCount = _repository.Add(new Sysfirealarminfo()
                {
                    deviceName = deviceAlarmBySmoke2DTO.deviceName,
                    storageCode = Listresult,
                    alarmType = deviceAlarmBySmoke2DTO.alarmType,
                    alarmInfo = deviceAlarmBySmoke2DTO.alarmInfo,
                    side = deviceAlarmBySmoke2DTO.side,
                    resource = deviceAlarmBySmoke2DTO.resource,
                    uploadDatetime = uploadDatetime,
                    RecordDatetime = DateTime.Now,
                });

                saveLog.saveMesLog("更新批量烟感报警信息UpdataAlarmInfoBySmoke2",
                    $"deviceName={deviceAlarmBySmoke2DTO.deviceName},alarmInfo={deviceAlarmBySmoke2DTO.alarmInfo}",
                    "修改成功");

                return groupCount > 0
                    ? ApiResult.Success("批量更新报警信息_烟感成功！")
                    : ApiResult.Error("批量更新报警信息_烟感失败,更新数据库失败！");
            }
            catch (Exception ex)
            {
                return ApiResult.Error($"批量更新报警信息_烟感失败，异常信息:{ex.Message}");
            }
        }
        public ApiResult UpdateLiveInfo(DeviceInfoDTO DeviceCode)
        {
            string kais = $"开始时间{DateTime.Now:yyyy-MM-dd HH:mm:ss:fff}";
            var stopwatch1 = Stopwatch.StartNew();
            string hs = "";
            ApiResult res;

            if (DeviceCode == null || string.IsNullOrEmpty(DeviceCode.deviceName))
            {
                saveLog.saveMesLog("更新心跳UpdataLiveInfo", DeviceCode?.deviceName,"设备信息参数不合法，设备名不能为空！");
                return ApiResult.Error("设备信息参数不合法，设备名不能为空！");
            }

            var DeviceInfo = _repository.Select<Sysfirealarmdevicelive>(Device => Device.SysPortName.Equals(DeviceCode.deviceName));
            if (DeviceInfo == null)
            {
                hs = "耗时" + stopwatch1.ElapsedMilliseconds;
                res = ApiResult.Error("更新心跳失败，设备名不存在！");
                ApiCallLogger.LogApiCall("UpdataLiveInfo", DeviceCode, kais + res.msg + hs);
                saveLog.saveMesLog("更新心跳UpdataLiveInfo", DeviceCode.deviceName,res.msg);
                return res;
            }

            try
            {
                if (!DateTime.TryParse(DeviceCode.uploadDatetime, out var uploadDatetime))
                    uploadDatetime = DateTime.Now; 

                int groupCount = _repository.UpdateColumns(new Sysfirealarmdevicelive()
                {
                    RecordDatetime = uploadDatetime,
                }, g => g.SysPortName == DeviceCode.deviceName, new string[] { "recordDatetime" });

                if (groupCount < 0)
                {
                    hs = "耗时" + stopwatch1.ElapsedMilliseconds;
                    res = ApiResult.Error("更新心跳失败！");
                    ApiCallLogger.LogApiCall("UpdataLiveInfo", DeviceCode, kais + res.msg + hs);
                    saveLog.saveMesLog("更新心跳UpdataLiveInfo", DeviceCode.deviceName, res.msg);
                    return res;
                }

                res = ApiResult.Success("更新心跳成功！");

                // 超时恢复逻辑
                string TimeoutThreshold = SysConfig.Params.TimeoutThreshold;
                int.TryParse(TimeoutThreshold, out int TimeoutThreshold_Int);
                TimeoutThreshold_Int = TimeoutThreshold_Int == 0 ? 5 : TimeoutThreshold_Int;

                if (DateTime.Now.Subtract(DeviceInfo.RecordDatetime ?? new DateTime()).TotalSeconds > TimeoutThreshold_Int * 60)
                {
                    string UniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;
                    var APIParameter = new Dictionary<string, object>
                    {
                        { "UniqueCoding", UniqueCoding },
                        { "Title", "DTS恢复心跳" },
                        { "Context", "DTS重新上传成功，恢复心跳" },
                        { "AlarmType", 0 },
                        { "UpdateTime", DateTime.Now }
                    };

                    var result = ExternalAPI.ExternalPost("FTS_A", "UpAlarmMsgOfDTS", APIParameter);
                    var result2 = ExternalAPI.ExternalPost("FTS_B", "UpAlarmMsgOfDTS", APIParameter);

                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                        string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value)),
                        result);
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",
                        string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value)),
                        result2);
                }

                hs = "耗时" + stopwatch1.ElapsedMilliseconds;
                ApiCallLogger.LogApiCall("UpdataLiveInfo", DeviceCode, kais + res.msg + hs);
                saveLog.saveMesLog("更新心跳UpdataLiveInfo", DeviceCode.deviceName, res.msg);
                return res;
            }
            catch (Exception ex)
            {
                hs = "耗时" + stopwatch1.ElapsedMilliseconds;
                res = ApiResult.Error($"更新心跳失败，异常信息:{ex.Message}");
                ApiCallLogger.LogApiCall("UpdataLiveInfo", DeviceCode, kais + res.msg + hs);
                saveLog.saveMesLog("更新心跳UpdataLiveInfo", DeviceCode.deviceName,res.msg);
                return res;
            }
        }
        public ApiResult UpdateTemperatureInfo(DeviceLoacationTempetatureDTO deviceLoacationTempetatureDTO)
        {
            if (deviceLoacationTempetatureDTO == null)
                return ApiResult.Error("传入的参数不能为空");

            if (deviceLoacationTempetatureDTO.processesParamKV == null || !deviceLoacationTempetatureDTO.processesParamKV.Any())
                return ApiResult.Error("传入的温度参数列表（processesParamKV）不能为空");

            try
            {
                foreach (var item in deviceLoacationTempetatureDTO.processesParamKV)
                {
                    var temperatures = new List<float> { item.t1, item.t2, item.t3, item.t4, item.t5, item.t6, item.t7, item.t8 }
                        .Where(t => t != 0).ToList();

                    string temperatureString = string.Join(",", temperatures);
                    float maxTemperature = temperatures.Any() ? temperatures.Max() : 0;
                    float minTemperature = temperatures.Any() ? temperatures.Min() : 0;
                    float averageTemperature = temperatures.Any() ? temperatures.Average() : 0;

                    var existingData = _repository.SelectList<sysstoragetemperature>()
                        .Where(g => g.StorageCode == item.storageCode)
                        .FirstOrDefault();

                    if (existingData != null && existingData.TemperatureList != null)
                    {
                        maxTemperature = Math.Max((byte)existingData.Maxstorage_temperature, maxTemperature);
                        minTemperature = Math.Min((byte)existingData.Minstorage_temperature, minTemperature);
                        averageTemperature = (float)((existingData.Average_temperature + averageTemperature) / 2);
                    }

                    _repository.UpdateColumns(new sysstoragetemperature()
                    {
                        TemperatureList = temperatureString,
                        Maxstorage_temperature = maxTemperature,
                        Minstorage_temperature = minTemperature,
                        Average_temperature = averageTemperature,
                        updatatime = DateTime.Now,
                    }, g => g.StorageCode == item.storageCode,
                       new string[] { "TemperatureList", "Maxstorage_temperature", "Minstorage_temperature", "Average_temperature", "updatatime" });
                }

                string serializedTemperatureInfo = JsonConvert.SerializeObject(deviceLoacationTempetatureDTO);

                int groupCount = _repository.Add(new Syslocationtemperatureinfo()
                {
                    TemperatureInfo = serializedTemperatureInfo,
                    RecordDatetime = DateTime.Now
                });

                return groupCount > 0
                    ? ApiResult.Success("上传库位温度成功！")
                    : ApiResult.Error("上传库位温度失败,更新数据库失败！");
            }
            catch (JsonSerializationException jsonEx)
            {
                return ApiResult.Error($"JSON序列化设备库位温度信息失败，原因：{jsonEx.Message}");
            }
            catch (Exception ex)
            {
                return ApiResult.Error($"上传库位温度出现未知异常，异常信息: {ex.Message}");
            }
        }
        public ApiResult UpdateSmokeStatus(DeviceStatusDTO deviceStatusDTO)
        {
            ApiResult res;
            try
            {
                if (deviceStatusDTO == null)
                    return ApiResult.Error("传入的参数不能为空!");

                if (string.IsNullOrEmpty(deviceStatusDTO.firefightingComponents))
                    return ApiResult.Error("消防元件名称不能为空!");
                if (string.IsNullOrEmpty(deviceStatusDTO.deviceStatus))
                    return ApiResult.Error("烟感状态不能为空!");
                if (string.IsNullOrEmpty(deviceStatusDTO.uploadDatetime) || !DateTime.TryParse(deviceStatusDTO.uploadDatetime, out var uploadTime))
                    return ApiResult.Error("上传时间不能为空或格式错误!");
                if (string.IsNullOrEmpty(deviceStatusDTO.side))
                    return ApiResult.Error("设备面（side）不能为空!");

                Sysfirealarmdevicestatus result = _repository.Context.Queryable<Sysfirealarmdevicestatus>()
                    .Where(deviceStatu => deviceStatu.firefightingComponents == deviceStatusDTO.firefightingComponents)
                    .Where(deviceStatu => deviceStatu.side == deviceStatusDTO.side)
                    .Where(deviceStatu => deviceStatu.resource == deviceStatusDTO.resource)
                    .First();

                string uniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;

                var alarm = _repository.Select<sysfirealarmtypetable>()
                    .Where(type => deviceStatusDTO.firefightingComponents.Contains(type.alarmdescription))
                    .ToList()
                    .FirstOrDefault();
                if (alarm == null)
                    return ApiResult.Error($"读取元器件对应的报警关系失败!{deviceStatusDTO.firefightingComponents}");

                // 4. 数据库操作 (Update / Add)
                if (result != null && result.ID > 0)
                {
                    int groupCount = _repository.Context.Updateable<Sysfirealarmdevicestatus>()
                        .SetColumns(deviceStatu => deviceStatu.deviceStatus == deviceStatusDTO.deviceStatus)
                        .SetColumns(deviceStatu => deviceStatu.firefightingComponents == deviceStatusDTO.firefightingComponents)
                        .SetColumns(deviceStatu => deviceStatu.uploadDatetime == uploadTime)
                        .SetColumns(deviceStatu => deviceStatu.recordDatetime == DateTime.Now)
                        .Where(w => w.ID == result.ID)
                        .ExecuteCommand();

                    if (groupCount < 0)
                    {
                        res = ApiResult.Error("更新烟感状态失败！");
                        ApiCallLogger.LogApiCall("UpdataSmokeStatus", deviceStatusDTO, res.msg);
                        return res;
                    }
                }
                else
                {
                    int addCount = _repository.Add(new Sysfirealarmdevicestatus()
                    {
                        firefightingComponents = deviceStatusDTO.firefightingComponents,
                        deviceStatus = deviceStatusDTO.deviceStatus,
                        side = deviceStatusDTO.side,
                        resource = deviceStatusDTO.resource,
                        uploadDatetime = uploadTime,
                        recordDatetime = DateTime.Now
                    });

                    if (addCount < 0)
                    {
                        res = ApiResult.Error("新增烟感状态失败！");
                        ApiCallLogger.LogApiCall("UpdataSmokeStatus", deviceStatusDTO, res.msg);
                        return res;
                    }
                }

                bool needNotify = result != null && result.ID > 0;
                if (!needNotify)
                {
                    needNotify = deviceStatusDTO.deviceStatus != "正常" || alarm.alarmtype == "1";
                }

                if (needNotify)
                {
                    var apiParameter = new Dictionary<string, object>
                    {
                        { "UniqueCoding", uniqueCoding },
                        { "Title", deviceStatusDTO.firefightingComponents },
                        { "Context", deviceStatusDTO.firefightingComponents + deviceStatusDTO.deviceStatus },
                        { "AlarmType", alarm.alarmtype },
                        { "UpdateTime", DateTime.Now }
                    };

                    if (result == null && deviceStatusDTO.deviceStatus == "正常" && alarm.alarmtype == "1")
                    {
                        apiParameter["AlarmType"] = "0";
                    }

                    bool isSuccess = SendFtsNotifications(deviceStatusDTO.side, apiParameter, out string errorMsg);
                    if (!isSuccess)
                    {
                        res = ApiResult.Error($"操作成功，但通知FTS失败：{errorMsg}");
                        ApiCallLogger.LogApiCall("UpdataSmokeStatus", deviceStatusDTO, res.msg);
                        return res;
                    }
                }

                // 6. 返回最终成功结果
                res = result != null && result.ID > 0
                    ? ApiResult.Success("更新烟感状态成功！")
                    : ApiResult.Success("新增烟感状态成功！");

                ApiCallLogger.LogApiCall("UpdataSmokeStatus", deviceStatusDTO, res.msg);
                return res;
            }
            catch (Exception ex)
            {
                res = ApiResult.Error($"更新烟感状态出现未知异常，异常信息 : {ex.Message}");
                ApiCallLogger.LogApiCall("UpdataSmokeStatus", deviceStatusDTO, res.msg);
                return res;
            }
        }

        private bool SendFtsNotifications(string side, Dictionary<string, object> apiParameter, out string errorMsg)
        {
            errorMsg = "";
            string logParams = string.Join("_", apiParameter.Select(a => a.Key + ":" + a.Value));
            string logContext = apiParameter["Context"]?.ToString() ?? "";

            var sidesToNotify = new List<string>();
            if (side.Contains("AB")) { sidesToNotify.Add("A"); sidesToNotify.Add("B"); }
            else if (side.Contains("A")) { sidesToNotify.Add("A"); }
            else if (side.Contains("B")) { sidesToNotify.Add("B"); }
            else
            {
                errorMsg = "未识别到面！" + side;
                return false;
            }

            foreach (var s in sidesToNotify)
            {
                string ftsName = s == "A" ? "FTS_A" : "FTS_B";
                var results = ExternalAPI.ExternalPost(ftsName, "UpAlarmMsgOfDTS", apiParameter);
                var response = TryParseApiResult(results);

                if (response != null && response.code == 200)
                {
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS", logParams, results);
                }
                else
                {
                    string msg = response?.msg ?? "返回结果解析失败";
                    errorMsg = $"{ftsName} 返回信息失败: {msg}";
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS", logParams, results);
                    return false;
                }
            }
            return true;
        }

        public ApiResult GetTemperatureInfo(GetTemDTO getTemDTO)
        {
            if (getTemDTO == null)
                return ApiResult.Error("传入的参数不能为空!");

            if (string.IsNullOrEmpty(getTemDTO.sslCode))
                return ApiResult.Error("传入库位不能为空!");

            var ssltem = _repository.Select<sysstoragetemperature>(code => code.StorageCode.Equals(getTemDTO.sslCode));
            if (ssltem == null)
                return ApiResult.Error("传入的库位号不存在!");

            saveLog.saveMesLog("获取库位温度GetTemperatureInfo(sysstoragetemperature表)",
                $"sslCode={getTemDTO.sslCode}",
                "成功");

            return ApiResult.Success("获取库位温度成功!", ssltem);
        }

        public ApiResult UpdateDeviceSystemAlarm(DeviceSystemAlarmDTO deviceSystemAlarmDTO)
        {
            if (deviceSystemAlarmDTO == null)
                return ApiResult.Error("传入的设备报警信息（System）参数不能为空！");
            if (string.IsNullOrEmpty(deviceSystemAlarmDTO.deviceName))
                return ApiResult.Error("设备名不能为空，请检查传入的参数！");
            if (string.IsNullOrEmpty(deviceSystemAlarmDTO.alarmInfo))
                return ApiResult.Error("报警信息不能为空，请检查传入的参数！");
            if (deviceSystemAlarmDTO.uploadDatetime == null)
                return ApiResult.Error("上传时间不能为空！");

            try
            {
                int groupCount = _repository.Add(new Sysfirealarminfo()
                {
                    deviceName = deviceSystemAlarmDTO.deviceName,
                    alarmInfo = deviceSystemAlarmDTO.alarmInfo,
                    uploadDatetime = DateTime.Parse(deviceSystemAlarmDTO.uploadDatetime),
                    RecordDatetime = DateTime.Now,
                });

                saveLog.saveMesLog(
                    "更新报警信息UpdataDeviceSystemAlarm(Sysfirealarminfo表)",
                    $"deviceName={deviceSystemAlarmDTO.deviceName},alarmInfo={deviceSystemAlarmDTO.alarmInfo},uploadDatetime={deviceSystemAlarmDTO.uploadDatetime}",
                    groupCount > 0 ? "成功" : "失败");

                return groupCount > 0
                    ? ApiResult.Success("更新报警信息_system成功！")
                    : ApiResult.Error("更新报警信息_system失败,更新数据库失败！");
            }
            catch (Exception ex)
            {
                saveLog.saveMesLog(
                    "UpdataDeviceSystemAlarm",
                    $"deviceName={deviceSystemAlarmDTO.deviceName},alarmInfo={deviceSystemAlarmDTO.alarmInfo}",
                    ex.Message);

                return ApiResult.Error($"更新报警信息_system出现异常，异常信息：{ex.Message}");
            }
        }

        public ApiResult UpdateLiveBeartTime(LiveHeartbeatDTO liveHeartbeatDTO)
        {
            if (liveHeartbeatDTO == null)
                return ApiResult.Error("传入的信息（liveHeartbeatDTO）参数不能为空！");
            if (string.IsNullOrEmpty(liveHeartbeatDTO.CheckInterval))
                return ApiResult.Error("传入的信息（CheckInterval）参数不能为空！");
            if (string.IsNullOrEmpty(liveHeartbeatDTO.TimeoutThreshold))
                return ApiResult.Error("传入的信息（TimeoutThreshold）参数不能为空！");

            try
            {
                if (!string.IsNullOrEmpty(liveHeartbeatDTO.CheckInterval))
                    SysConfig.Params.HeartbeatMonitor.CheckInterval = liveHeartbeatDTO.CheckInterval;

                if (!string.IsNullOrEmpty(liveHeartbeatDTO.TimeoutThreshold))
                    SysConfig.Params.HeartbeatMonitor.TimeoutThreshold = liveHeartbeatDTO.TimeoutThreshold;

                SysConfig.SaveConfig();
                SysConfig.InitConfig();

                saveLog.saveMesLog(
                    "修改心跳配置UpdateLiveHeartbeatTime",
                    $"TimeoutThreshold={liveHeartbeatDTO.TimeoutThreshold},CheckInterval={liveHeartbeatDTO.CheckInterval}",
                    "修改成功");

                return ApiResult.Success("修改心跳时间间隔成功！");
            }
            catch (Exception ex)
            {
                saveLog.saveMesLog(
                    "UpdateLiveHeartbeatTime",
                    $"TimeoutThreshold={liveHeartbeatDTO?.TimeoutThreshold},CheckInterval={liveHeartbeatDTO?.CheckInterval}",
                    ex.Message);

                return ApiResult.Error($"修改心跳时间间隔异常，异常信息：{ex.Message}");
            }
        }

        public ApiResult GetLiveHeartbeatConfig()
        {
            try
            {
                // 1. 读取当前配置
                var config = new LiveHeartbeatDTO
                {
                    CheckInterval = SysConfig.Params.HeartbeatMonitor.CheckInterval,
                    TimeoutThreshold = SysConfig.Params.HeartbeatMonitor.TimeoutThreshold
                };

                // 2. 记录查询日志（按 3 参数规范：接口名, 参数, 结果）
                saveLog.saveMesLog(
                    "查询心跳配置GetLiveHeartbeatConfig",
                    $"CheckInterval={config.CheckInterval},TimeoutThreshold={config.TimeoutThreshold}",
                    "查询成功");

                // 3. 返回成功结果
                return ApiResult.Success("查询心跳配置成功", config);
            }
            catch (Exception ex)
            {
                // 4. 记录异常日志（原代码缺失异常日志）
                saveLog.saveMesLog(
                    "查询心跳配置GetLiveHeartbeatConfig",
                    "",
                    $"异常：{ex.Message}");

                return ApiResult.Error($"查询心跳配置异常，异常信息: {ex.Message}");
            }
        }
        public ApiResult SyncLocationStatus(string mian, string location, string state, string time)
        {
            if (string.IsNullOrEmpty(mian))
                return ApiResult.Error("面（mian）参数不能为空！");
            if (state != "2")
                return ApiResult.Error("入库状态参数错误，必须为2");

            try
            {
                // 1. 准备接口参数（注：这里传的 Title 和 Context 看起来是从心跳代码里复制过来的，实际业务需要你确认）
                string UniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;
                var apiParameter = new Dictionary<string, object>
        {
            { "UniqueCoding", UniqueCoding },
            { "Title", "DTS恢复心跳" },
            { "Context", "DTS重新上传成功，恢复心跳" },
            { "AlarmType", 0 },
            { "UpdateTime", DateTime.Now }
        };

                // 2. 确定要通知的面
                var sidesToNotify = new List<string>();
                if (mian.Contains("AB")) { sidesToNotify.Add("A"); sidesToNotify.Add("B"); }
                else if (mian.Contains("A")) { sidesToNotify.Add("A"); }
                else if (mian.Contains("B")) { sidesToNotify.Add("B"); }
                else
                {
                    return ApiResult.Error($"未识别到面：{mian}");
                }

                // 3. 统一调用并处理返回结果
                string logParams = string.Join("_", apiParameter.Select(a => a.Key + ":" + a.Value));
                foreach (var s in sidesToNotify)
                {
                    string ftsName = s == "A" ? "FTS_A" : "FTS_B";
                    var result = ExternalAPI.ExternalPost(ftsName, "SyncLocationStatus", apiParameter);

                    saveLog.saveMesLog("上传FTS获取十分钟内入库库位SyncLocationStatus",
                        logParams,
                        result);

                    var response = TryParseApiResult(result);
                    if (response == null || response.code != 200)
                    {
                        return ApiResult.Error($"获取FTS_{s}面十分钟内入库信息失败！FTS返回信息失败：{response?.msg}");
                    }
                }

                return ApiResult.Success("同步库位信息成功");
            }
            catch (Exception ex)
            {
                saveLog.saveMesLog(
                    "上传FTS获取十分钟内入库库位SyncLocationStatus异常",
                    "",
                    $"异常信息：{ex.Message}");

                return ApiResult.Error($"同步库位信息异常，异常信息：{ex.Message}");
            }
        }

        private static ApiResult TryParseApiResult(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;
            try
            {
                return JsonConvert.DeserializeObject<ApiResult>(json);
            }
            catch
            {
                return null;
            }
        }
        // 请求参数模型
        public class SyncLocationRequest
        {
            public string location { get; set; } = "";
            public int state { get; set; }
            public string time { get; set; } = "";
        }

        // 响应参数模型
        public class SyncLocationResponse
        {
            public int code { get; set; }
            public List<LocationInfo> message { get; set; } = new List<LocationInfo>();
        }

        // 库位信息模型
        public class LocationInfo
        {
            public string location { get; set; } = "";
            public int state { get; set; }
            public string time { get; set; } = "";
        }
        public class SaveMesLog
        {
            private string _sPath = @"D:\FIRELOG\";
            public string sPath
            {
                get { return _sPath; }
            }
            public string _sMsg = "";

            public SaveMesLog()
            {
                if (!System.IO.Directory.Exists(_sPath))
                    System.IO.Directory.CreateDirectory(_sPath);
            }

            public void saveMesLog(string sInterfaceMsg, string sParams, string sRtnMsg)
            {
                try
                {
                    if (!System.IO.Directory.Exists(_sPath + sInterfaceMsg + "\\"))
                        System.IO.Directory.CreateDirectory(_sPath + sInterfaceMsg + "\\");

                    string sFileName = _sPath + sInterfaceMsg + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".csv";
                    bool blExist = System.IO.File.Exists(sFileName);

                    using (var fs = new System.IO.FileStream(sFileName, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.ReadWrite))
                    using (var sw = new System.IO.StreamWriter(fs, Encoding.UTF8))
                    {
                        sw.AutoFlush = true;
                        if (!blExist)
                            sw.WriteLine("Param,Message");

                        // CSV 转义：含逗号/引号/换行的字段用双引号包裹，内部双引号翻倍
                        string sWrMsg = EscapeCsv(sParams) + "," + EscapeCsv(sRtnMsg);
                        sw.WriteLine(sWrMsg);
                    }
                }
                catch (Exception ex)
                {
                    _sMsg = ex.Message;
                }
            }

            private static string EscapeCsv(string value)
            {
                if (string.IsNullOrEmpty(value))
                    return "";
                if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                    return "\"" + value.Replace("\"", "\"\"") + "\"";
                return value;
            }
        }
    }
}