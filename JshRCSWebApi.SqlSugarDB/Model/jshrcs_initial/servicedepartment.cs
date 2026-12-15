using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicedepartment : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicedepartment()
        {
        }

        /// <summary>
        /// 上级部门
        /// </summary>
        public System.Int32? sdParentID { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public System.String sdSort { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public System.String sdName { get; set; }

        /// <summary>
        /// 部门简介
        /// </summary>
        public System.String sdBriefIntroduction { get; set; }

        /// <summary>
        /// 部门管理人员ID
        /// </summary>
        public System.String sdDepartmentManagerIDs { get; set; }

        /// <summary>
        /// 部门管理人员名称
        /// </summary>
        public System.String sdDepartmentManagerNames { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public System.Boolean? sdPassed { get; set; }

    }
}