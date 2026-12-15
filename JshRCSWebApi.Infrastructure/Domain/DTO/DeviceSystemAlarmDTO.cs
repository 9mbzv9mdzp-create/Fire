using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class DeviceSystemAlarmDTO
    {
        /// <summary>
        /// 具体报警信息
        /// </summary>
        public string? alarmInfo { get; set; }

        /// <summary>
        /// 系统名称，例如：DTS系统、烟感系统
        /// </summary>
        public string? deviceName { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        public string? uploadDatetime { get; set; }
    }
}
