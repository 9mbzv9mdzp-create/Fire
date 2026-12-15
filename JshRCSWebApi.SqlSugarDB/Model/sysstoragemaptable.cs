using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model
{
    public class sysstoragemaptable
    {
        /// <summary>
        /// 备  注:
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }

        /// <summary>
        /// 备  注:报警代码
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "somkecode")]
        public string? somkecode { get; set; }
        /// <summary>
        /// 备  注:映射库位开始库位
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "storagecodestart")]
        public string? storagecodestart { get; set; }
        /// <summary>
        /// 备  注:映射库位结束库位
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "storagecodeend")]
        public string? storagecodeend { get; set; }
        /// <summary>
        /// 备  注:描述
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "Description")]
        public string? Description { get; set; }
    }
}
