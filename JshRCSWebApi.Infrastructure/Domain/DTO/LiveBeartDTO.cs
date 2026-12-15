using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    public class LiveHeartbeatDTO
    {
        /// <summary>
        /// 备  注:心跳检测时间间隔
        ///</summary>
        public string? CheckInterval { get; set; }

        /// <summary>
        /// 备  注:心跳超时报警时间
        ///</summary>
        public string? TimeoutThreshold { get; set; }
    }
}
