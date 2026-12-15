using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace Models
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("sysfirealarminfo")]
    public class Sysfirealarminfo
    {
        /// <summary>
        /// 备  注:
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="ID" ,IsPrimaryKey = true,IsIdentity = true) ]
        public int ID  { get; set;  } 
     
        /// <summary>
        /// 备  注:设备名称，存DTS主机1，DTS主机2，烟感主机1，烟感主机2这种
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName= "deviceName") ]
        public string? deviceName { get; set;  } 
     
        /// <summary>
        /// 备  注:例子：GWLH01-01-26-31、CWJZ02-01-23-22；（哪个巷道-哪行-哪列-哪层）
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName= "storageCode")]
        public string? storageCode { get; set;  } 
        /// <summary>
        /// 备  注:DTS温差报警、DTS定温报警、烟感报警
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="alarmType") ]
        public string? alarmType { get; set;  } 
     
        /// <summary>
        /// 备  注:详细信息需含报警巷道，具体库位，类型，实际检测情况(具体温度值或有烟感信号)与设定报警条件（设定报警温度条件或有烟感信号）
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "alarmInfo") ]
        public string? alarmInfo { get; set;  } 
     
        /// <summary>
        /// 备  注:接口上传的时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "uploadDatetime") ]
        public DateTime? uploadDatetime { get; set;  } 
     
        /// <summary>
        /// 备  注:插入这条数据的时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="recordDatetime" ) ]
        public DateTime? RecordDatetime  { get; set;  }

        /// <summary>
        /// 备  注:面
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "side")]
        public string? side { get; set; }
        /// <summary>
        /// 备  注:资源号
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "resource")]
        public string? resource { get; set; }


    }
    
}