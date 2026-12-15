using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class sitetype : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public sitetype()
        {
        }

        /// <summary>
        /// 站点类型名称
        /// </summary>
        public System.String stName { get; set; }

        /// <summary>
        /// 站点种类（普通站点、障碍物）
        /// </summary>
        public int stSiteKind { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public int stWidth { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public int stHeight { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public System.String stImage { get; set; }

    }
}