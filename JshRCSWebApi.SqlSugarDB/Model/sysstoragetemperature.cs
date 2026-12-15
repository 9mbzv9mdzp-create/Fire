using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model
{
    /// <summary>
    /// 
    ///</summary>
    [SugarTable("sysstoragetemperature")]
    public class sysstoragetemperature
    {
        /// <summary>
        /// 备  注:
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }

        /// <summary>
        /// 备  注:区域编号
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "StoGroup")]
        public string? StoGroup { get; set; }
        /// <summary>
        /// 备  注:库位编码
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "StorageCode")]
        public string? StorageCode { get; set; }

        ///// <summary>
        ///// 备  注:托盘编码
        ///// 默认值:
        /////</summary>
        //[SugarColumn(ColumnName = "TrayCode")]
        //public string? TrayCode { get; set; }


        /// <summary>
        /// 备  注:温度列表
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "TemperatureList")]
        public string? TemperatureList { get; set; }

        ///// <summary>
        ///// 备  注:入库温度
        ///// 默认值:
        /////</summary>
        //[SugarColumn(ColumnName = "Instorage_temperature")]
        //public float? Instorage_temperature { get; set; }

        ///// <summary>
        ///// 备  注:出库温度
        ///// 默认值:
        /////</summary>
        //[SugarColumn(ColumnName = "Outstorage_temperature")]
        //public float? Outstorage_temperature { get; set; }

        /// <summary>
        /// 备  注:最高温度
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "Maxstorage_temperature")]
        public float? Maxstorage_temperature { get; set; }

        /// <summary>
        /// 备  注:最低温度
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "Minstorage_temperature")]
        public float? Minstorage_temperature { get; set; }

        /// <summary>
        /// 备  注:平均温度
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "Average_temperature")]
        public float? Average_temperature { get; set; }

        /// <summary>
        /// 备  注:更新时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "updatatime")]
        public DateTime? updatatime { get; set; }
    }
}
