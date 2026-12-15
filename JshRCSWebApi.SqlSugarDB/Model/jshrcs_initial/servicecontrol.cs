using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicecontrol : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicecontrol()
        {
        }

        /// <summary>
        /// 所属菜单
        /// </summary>
        public System.Int32? scSMID { get; set; }

        /// <summary>
        /// 控件名称
        /// </summary>
        public System.String scName { get; set; }

        /// <summary>
        /// 控件类型
        /// </summary>
        public System.String scType { get; set; }

        /// <summary>
        /// 控件简介
        /// </summary>
        public System.String scBriefIntroduction { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public System.Boolean? scPassed { get; set; }

    }
}