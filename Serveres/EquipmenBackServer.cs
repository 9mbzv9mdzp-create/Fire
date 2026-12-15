using JshRCSWebApi.Infrastructure.Domain.DTO;
using JshRCSWebApi.SqlSugarDB.Model;
using JshWMSWeb.Util.Request;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Models;
using ServiceStack;
using SqlSugar.Repository;
using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static JshRCSWebApi.ServiceImpl.DeviceInfoManage.DeviceInfoImpl;

public class HeartbeatMonitorService : BackgroundService
{
    private readonly ILogger<HeartbeatMonitorService> _logger;
    private readonly IServiceProvider _serviceProvider;

    //private readonly TimeSpan _checkInterval;// = TimeSpan.FromSeconds(SysConfig.Params.HeartbeatMonitor.CheckInterval);

    //private readonly TimeSpan _timeoutThreshold;// = TimeSpan.FromMinutes(SysConfig.Params.HeartbeatMonitor.TimeoutThreshold);

    public HeartbeatMonitorService(
        ILogger<HeartbeatMonitorService> logger,
        IServiceProvider serviceProvider) // 只注入 IServiceProvider
    {
        _logger = logger;
        _serviceProvider = serviceProvider;

        // 初始加载配置
       // ReloadConfiguration();
    }

    SaveMesLog saveLog = new SaveMesLog();
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("心跳监控服务已启动");
        string checkInterval = SysConfig.Params.HeartbeatMonitor.CheckInterval;
        TimeSpan _checkInterval = TimeSpan.FromSeconds(double.Parse(checkInterval));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // 在作用域内执行检查
                using (var scope = _serviceProvider.CreateScope())
                {
                    // 从作用域获取仓储实例
                    var repository = scope.ServiceProvider.GetRequiredService<Repository<dynamic>>();
                    await CheckHeartbeatsAsync(repository, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "心跳检查时发生错误");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("心跳监控服务已停止");
    }

    private async Task CheckHeartbeatsAsync(Repository<dynamic> repository, CancellationToken ct)
    {
        string timeoutThreshold = SysConfig.Params.HeartbeatMonitor.TimeoutThreshold;
        TimeSpan _timeoutThreshold = TimeSpan.FromMinutes(double.Parse(timeoutThreshold));
        var currentTime = DateTime.Now;
        var thresholdTime = currentTime - _timeoutThreshold;
        bool anyAlerts = false;
        var devices = repository.Select<Sysfirealarmdevicelive>().Where(dn => dn.SysName.Contains("系统")).ToList();
        if (devices == null || !devices.Any())
        {
            _logger.LogInformation("未查询到任何系统的心跳设备名称");
        }
        else
        {
            foreach (var device in devices)
            {
                if (device.RecordDatetime < thresholdTime)
                {
                    _logger.LogWarning(
                        "设备 {DeviceName} 心跳超时! 最后心跳: {LastHeartbeat}",
                        device.SysName,
                        device.RecordDatetime);

                    anyAlerts = true;
                    await SendAlertNotification(repository,device.SysName, device.RecordDatetime);
                }
            }
        }

        if (anyAlerts)
        {
            _logger.LogInformation("完成超时设备状态更新");
        }
    }
    private async Task SendAlertNotification(Repository<dynamic> repository,string deviceName, DateTime? lastHeartbeat)
    {
        var alertMessage = $"设备 {deviceName} DTS掉线，请检查DTS通讯状态！: {lastHeartbeat:yyyy-MM-dd HH:mm:ss}";
        string UniqueCoding = SysConfig.Params.UniqueCode.UniqueCoding;
        var alarmtypedes = repository.Select<sysfirealarmtypetable>().Where(type => type.alarmdescription.Contains("心跳")).First();
        if (alarmtypedes == null)
            _logger.LogInformation("未查询到心跳对应的报警类型");
        Dictionary<string, object> APIParameter = new Dictionary<string, object>();
        APIParameter.Add("UniqueCoding", UniqueCoding);
        APIParameter.Add("Title", "DTS离线告警");
        APIParameter.Add("Context", alertMessage);
        APIParameter.Add("AlarmType", alarmtypedes.alarmtype);//0恢复小车运行,1停止接收所有任务,2其他报警不做处理
        APIParameter.Add("UpdateTime", DateTime.Now);
        if (deviceName != "")
        {
            var result = ExternalAPI.ExternalPost("FTS_A", "UpAlarmMsgOfDTS", APIParameter);
            var result2 = ExternalAPI.ExternalPost("FTS_B", "UpAlarmMsgOfDTS", APIParameter);
            ApiResult response = JsonConvert.DeserializeObject<ApiResult>(result);
            ApiResult response2 = JsonConvert.DeserializeObject<ApiResult>(result2);
            if (response != null && response2 != null)
            {
                if (response.code == 200)
                {
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS",string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value).ToArray()), result);
                }
                if(response2.code == 200)
                {
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS", string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value).ToArray()), result2);
                }
                else
                {
                    _logger.LogWarning("FTS返回结果失败", response.msg + response2.msg);
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS", string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value).ToArray()), result);
                    saveLog.saveMesLog("上传FTS状态UpAlarmMsgOfDTS", string.Join("_", APIParameter.Select(a => a.Key + ":" + a.Value).ToArray()), result2);
                }
            }
            else
            {
                _logger.LogWarning("解析FTS返回结果失败", result);
            }
        }
        _logger.LogWarning("发送设备报警: {AlertMessage}", alertMessage);
        // 实际报警发送逻辑...
    }

}
