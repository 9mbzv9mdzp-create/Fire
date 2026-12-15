using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace Models
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("sysfirealarmdevicestatus")]
    public class Sysfirealarmdevicestatus
    {
        
     
        /// <summary>
        /// 备  注:
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="ID" ,IsPrimaryKey = true,IsIdentity = true) ]
        public int ID  { get; set;  }

        /// <summary>
        /// 备  注:消防元件名称
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName= "firefightingComponents") ]
        public string? firefightingComponents { get; set;  } 
     
        /// <summary>
        /// 备  注:正常、故障
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="deviceStatus" ) ]
        public string? deviceStatus { get; set;  } 
     
        /// <summary>
        /// 备  注:接口上传的时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="uploadDatetime" ) ]
        public DateTime? uploadDatetime { get; set;  }
        /// <summary>
        /// 备  注:面
        ///</summary>
        [SugarColumn(ColumnName = "side")]
        public string? side { get; set; }
        /// <summary>
        /// 备  注:资源号
        ///</summary>
        [SugarColumn(ColumnName = "resource")]
        public string? resource { get; set; }
        /// <summary>
        /// 备  注:插入这条数据的时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="recordDatetime" ) ]
        public DateTime? recordDatetime  { get; set;  } 
    

    }
    
}