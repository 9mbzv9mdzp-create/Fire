using System;
using System.Collections.Generic;
using System.Linq;
using SqlSugar;
namespace Models
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("syslocationtemperatureinfo")]
    public class Syslocationtemperatureinfo
    {
       
        /// <summary>
        /// 备  注:
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="ID" ,IsPrimaryKey = true,IsIdentity = true) ]
        public int ID  { get; set;  } 
     
        /// <summary>
        /// 备  注:库位温度记录信息
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="temperatureInfo" ) ]
        public string? TemperatureInfo  { get; set;  } 
     
        /// <summary>
        /// 备  注:记录时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName="recordDatetime" ) ]
        public DateTime? RecordDatetime  { get; set;  } 
    

    }
    
}