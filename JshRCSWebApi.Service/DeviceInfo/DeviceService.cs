using JshRCSWebApi.Infrastructure;
using JshRCSWebApi.Infrastructure.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace JshRCSWebApi.Service.DeviceInfo
{
    public interface DeviceService
    {
        ApiResult UpdateLiveInfo(DeviceInfoDTO deviceInfoDTO);

        ApiResult UpdateAlarmInfoByDts(DeviceAlarmByDtsDTO deviceAlarmByDtsDTO);

        ApiResult UpdateAlarmInfoBySmoke(DeviceAlarmBySmokeDTO deviceAlarmBySmokeDTO);

        ApiResult UpdateAlarmInfoBySmoke2(DeviceAlarmBySmoke2DTO deviceAlarmBySmoke2DTO);

        ApiResult UpdateSmokeStatus(DeviceStatusDTO deviceStatusDTO);

        ApiResult UpdateTemperatureInfo(DeviceLoacationTempetatureDTO deviceLoacationTempetatureDTO);

        ApiResult GetTemperatureInfo(GetTemDTO getTemDTO);

        ApiResult UpdateDeviceSystemAlarm(DeviceSystemAlarmDTO deviceSystemAlarmDTO);

        ApiResult UpdateLiveBeartTime(LiveHeartbeatDTO liveHeartbeatDTO);

        ApiResult GetLiveHeartbeatConfig();
    }
}