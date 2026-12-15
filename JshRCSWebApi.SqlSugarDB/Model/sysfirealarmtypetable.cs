using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model
{
    [SugarTable("sysfirealarmtypetable")]
    public class sysfirealarmtypetable
    {
        /// <summary>
        /// 备  注:ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }

        /// <summary>
        /// 备  注:报警类型描述
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "alarmdescription")]
        public string? alarmdescription { get; set; }

        /// <summary>
        /// 备  注:报警类型
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "alarmtype")]
        public string? alarmtype { get; set; }
    }
}
