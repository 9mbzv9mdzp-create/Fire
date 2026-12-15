using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 机器人配置表
    ///</summary>
    [SugarTable("vehicleConfig")]
    public class vehicleConfig
    {
        /// <summary>
        /// 主键自增ID 
        ///</summary>
        [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// 配置名 
        ///</summary>
        [SugarColumn(ColumnName = "configName")]
        public string configName { get; set; }
        /// <summary>
        /// 配置类型名 
        ///</summary>
        [SugarColumn(ColumnName = "configTypeName")]
        public string configTypeName { get; set; }
        /// <summary>
        /// 当前值 
        ///</summary>
        [SugarColumn(ColumnName = "currentValue")]
        public string currentValue { get; set; }
        /// <summary>
        /// 默认值 
        ///</summary>
        [SugarColumn(ColumnName = "defaultValue")]
        public string defaultValue { get; set; }
        /// <summary>
        /// 最大值 
        ///</summary>
        [SugarColumn(ColumnName = "maxValue")]
        public string maxValue { get; set; }
        /// <summary>
        /// 最小值 
        ///</summary>
        [SugarColumn(ColumnName = "minValue")]
        public string minValue { get; set; }
        /// <summary>
        /// 描述 
        ///</summary>
        [SugarColumn(ColumnName = "desc")]
        public string desc { get; set; }
        /// <summary>
        /// 分组 
        ///</summary>
        [SugarColumn(ColumnName = "group")]
        public string group { get; set; }
    }

}
