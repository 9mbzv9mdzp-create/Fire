using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class area : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public area()
        {
        }
        /// <summary>
        /// 区域名称
        /// </summary>
        public System.String aName { get; set; }

    }
}