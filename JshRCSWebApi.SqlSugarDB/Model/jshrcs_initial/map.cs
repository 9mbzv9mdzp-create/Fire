using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    public class map : BaseEntity
    {
        public map()
        { 
            
        }


        /// <summary>
        /// 地图名称
        /// </summary>
        public string mName { get; set; } = string.Empty;

        /// <summary>
        /// 站点描述
        /// </summary>
        public string mDesc { get; set; } = string.Empty;

        /// <summary>
        /// 站点ID
        /// </summary>
        public string mID { get; set; }

        /// <summary>
        /// 站点角度
        /// </summary>
        public Double? mR { get; set; }

        /// <summary>
        /// 站点类型
        /// </summary>
        public string mType { get; set; } = string.Empty;

        /// <summary>
        /// 站点坐标 X
        /// </summary>
        public double? mX { get; set; }
        /// <summary>
        /// 站点坐标Y
        /// </summary>
        public double? mY { get; set; }

        //站点取放类型
        public int mGetPutType { get; set; }
    }
}
