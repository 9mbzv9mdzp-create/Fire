using JshRCSWebApi.Infrastructure.Domain.DTO;
using JshRCSWebApi.Service.DeviceInfo;
using Microsoft.AspNetCore.Mvc;

namespace JshRCSWebApi.API.Controllers
{
    public class DeviceInfo : BaseController
    {
        private readonly DeviceService _deviceService;

        public DeviceInfo(DeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        /// <summary>
        /// 更新心跳信息
        /// </summary>
        [HttpPost]
        public ApiResult UpdateLiveInfo([FromBody] DeviceInfoDTO deviceInfoDTO)
            => _deviceService.UpdateLiveInfo(deviceInfoDTO);

        /// <summary>
        /// 更新设备报警_DTS
        /// </summary>
        [HttpPost]
        public ApiResult UpdateAlarmInfoByDts([FromBody] DeviceAlarmByDtsDTO deviceAlarmByDtsDTO)
            => _deviceService.UpdateAlarmInfoByDts(deviceAlarmByDtsDTO);

        /// <summary>
        /// 更新设备报警_烟感
        /// </summary>
        [HttpPost]
        public ApiResult UpdateAlarmInfoBySmoke([FromBody] DeviceAlarmBySmokeDTO deviceAlarmBySmokeDTO)
            => _deviceService.UpdateAlarmInfoBySmoke(deviceAlarmBySmokeDTO);

        /// <summary>
        /// 更新设备报警_烟感(批量更新)
        /// </summary>
        [HttpPost]
        public ApiResult UpdateAlarmInfoBySmoke2([FromBody] DeviceAlarmBySmoke2DTO deviceAlarmBySmoke2DTO)
            => _deviceService.UpdateAlarmInfoBySmoke2(deviceAlarmBySmoke2DTO);

        /// <summary>
        /// 更新消防元件状态
        /// </summary>
        [HttpPost]
        public ApiResult UpdateSmokeStatus([FromBody] DeviceStatusDTO deviceStatusDTO)
            => _deviceService.UpdateSmokeStatus(deviceStatusDTO);

        /// <summary>
        /// 上传库位温度
        /// </summary>
        [HttpPost]
        public ApiResult UpdateTemperatureInfo([FromBody] DeviceLoacationTempetatureDTO deviceLoacationTempetatureDTO)
            => _deviceService.UpdateTemperatureInfo(deviceLoacationTempetatureDTO);

        /// <summary>
        /// 获取单个库位温度
        /// </summary>
        [HttpPost]
        public ApiResult GetTemperatureInfo([FromBody] GetTemDTO getTemDTO)
            => _deviceService.GetTemperatureInfo(getTemDTO);

        /// <summary>
        /// 上传消防系统自身报警
        /// </summary>
        [HttpPost]
        public ApiResult UpdateDeviceSystemAlarm([FromBody] DeviceSystemAlarmDTO deviceSystemAlarmDTO)
            => _deviceService.UpdateDeviceSystemAlarm(deviceSystemAlarmDTO);

        /// <summary>
        /// 更新心跳间隔
        /// </summary>
        [HttpPost]
        public ApiResult UpdateLiveBeartTime([FromBody] LiveHeartbeatDTO liveHeartbeatDTO)
            => _deviceService.UpdateLiveBeartTime(liveHeartbeatDTO);

        /// <summary>
        /// 获取心跳间隔
        /// </summary>
        [HttpGet]
        public ApiResult GetLiveHeartbeatConfig()
            => _deviceService.GetLiveHeartbeatConfig();
    }
}