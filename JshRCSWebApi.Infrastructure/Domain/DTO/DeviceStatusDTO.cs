using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class DeviceStatusDTO
    {
        /// <summary>
        /// 消防元件状态
        /// </summary>
        public string? deviceStatus { get; set; }

        /// <summary>
        /// 消防元件名称
        /// </summary>
        public string? firefightingComponents { get; set; }

        /// <summary>
        /// 报警类型
        /// </summary>
        public int? AlarmType { get; set; }

        /// <summary>
        /// 设备资源号
        /// </summary>
        public string? resource { get; set; }

        /// <summary>
        /// 生产面标识
        /// </summary>
        public string? side  { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        public string? uploadDatetime { get; set; }
    }
}
