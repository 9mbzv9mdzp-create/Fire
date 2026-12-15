using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class DeviceAlarmBySmoke2DTO
    {
        /// <summary>
        /// 具体报警信息，由消防系统自己编辑
        /// </summary>
        public string? alarmInfo { get; set; }

        /// <summary>
        /// 报警类型
        /// </summary>
        public string? alarmType { get; set; }

        /// <summary>
        /// 系统名称，例如：DTS系统、烟感系统
        /// </summary>
        public string? deviceName { get; set; }

        /// <summary>
        /// 设备资源号
        /// </summary>
        public string? resource { get; set; }

        /// <summary>
        /// 生产面标识
        /// </summary>
        public string? side { get; set; }

        /// <summary>
        /// 吸气式烟感编号（具体名名称现场定）
        /// </summary>
        public string? somkeCode  { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        public string? uploadDatetime { get; set; }
    }
}
