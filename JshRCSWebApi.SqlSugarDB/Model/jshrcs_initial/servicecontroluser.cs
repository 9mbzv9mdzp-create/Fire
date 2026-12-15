using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicecontroluser : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicecontroluser()
        {
        }


        /// <summary>
        /// 控件ID
        /// </summary>
        public System.Int32? scuSCID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public System.Int32? scuSUID { get; set; }

        /// <summary>
        /// 权限
        /// </summary>
        public System.String scuJurisdiction { get; set; }

    }
}