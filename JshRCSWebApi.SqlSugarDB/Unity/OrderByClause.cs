using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static SqlSugar.Unity.QueryCondition;

namespace SqlSugar.Unity
{
    public class OrderByClause
    {
        /// <summary>
     /// 排序字段
     /// </summary>
        public string Sort { get; set; }
        /// <summary>
        /// 排序类型
        /// </summary>
        public OrderSequence Order { get; set; }
    }
}
