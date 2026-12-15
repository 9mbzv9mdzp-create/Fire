using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicerole : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicerole()
        {
        }

        /// <summary>
        /// 部门
        /// </summary>
        public System.Int32? srSDID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public System.String srName { get; set; }

        /// <summary>
        /// 菜单权限
        /// </summary>
        public System.String srJurisdiction { get; set; }

        /// <summary>
        /// 控件权限
        /// </summary>
        public System.String srControl { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public System.Boolean? srPassed { get; set; }

        /// <summary>
        /// 角色简介
        /// </summary>
        public System.String srBriefIntroduction { get; set; }

    }
}