using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class serviceuser : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public serviceuser()
        {
        }

        /// <summary>
        /// 卡号
        /// </summary>
        public System.String suCardNum { get; set; }

        /// <summary>
        /// 所属部门
        /// </summary>
        public System.Int32? suSDID { get; set; }

        /// <summary>
        /// 所属角色
        /// </summary>
        public System.Int32? suSRID { get; set; }

        /// <summary>
        /// 账号
        /// </summary>
        public System.String suAccountNum { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public System.String suName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public System.String suPwd { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public System.String suSex { get; set; }

        /// <summary>
        /// 用户简介
        /// </summary>
        public System.String suBriefIntroduction { get; set; }

        /// <summary>
        /// 权限
        /// </summary>
        public System.String suJurisdiction { get; set; }

        /// <summary>
        /// 控件权限
        /// </summary>
        public System.String suControl { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public System.Boolean? suPassed { get; set; }

    }
}