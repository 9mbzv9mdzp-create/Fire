using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class HeartbeatRecordDTO
    {
        public int ID { get; set; }
        public string sysName { get; set; } // 设备标识
        public DateTime recordDatetime { get; set; } // 最后心跳时间
    }
}
