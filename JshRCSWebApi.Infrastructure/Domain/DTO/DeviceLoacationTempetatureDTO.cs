using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.Infrastructure.Domain.DTO
{
    /// <summary>
    /// 备  注:库位温度记录信息
    ///</summary>
    public class DeviceLoacationTempetatureDTO
    {
        /// <summary>
        /// 
        /// </summary>
        public string site { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string line { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string side { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string resource { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime timestamp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime uploadDatetime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ProcessesParamKVItem>? processesParamKV { get; set; }
    }

    //如果好用，请收藏地址，帮忙分享。
    public class ProcessesParamKVItem
    {
        /// <summary>
        /// 
        /// </summary>
        public string storageCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t1 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t4 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t5 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t6 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t7 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public float t8 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime storageTimestamp { get; set; }
    }
}
