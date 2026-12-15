using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace Models
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("sysfirealarmdevicelive")]
    public class Sysfirealarmdevicelive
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
        [SugarColumn(ColumnName="sysName" ) ]
        public string? SysName  { get; set; }

        /// <summary>
        /// 备  注:设备主机名
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "sysPortName")]
        public string? SysPortName { get; set; }

        /// <summary>
        /// 备  注:插入这条数据的时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="recordDatetime" ) ]
        public DateTime? RecordDatetime  { get; set;  } 
    

    }
    
}