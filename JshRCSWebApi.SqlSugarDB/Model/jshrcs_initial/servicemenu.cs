using SqlSugar;
using System.Drawing;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicemenu : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicemenu()
        {
        }

        /// <summary>
        /// 上级菜单
        /// </summary>
        public int smParentID { get; set; }

        /// <summary>
        /// 菜单名称
        /// </summary>
        public string smTitle { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string smPath { get; set; }
        /// <summary>
        /// 重定向路径
        /// </summary>
        public string smRedirect { get; set; }  

        /// <summary>
        /// 名称
        /// </summary>
        public string smName { get; set; }
        /// <summary>
        /// 组件
        /// </summary>

        public string smComponent { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string smIcon { get; set; }

        /// <summary>
        /// 是否是叶子节点（Y/N）
        /// </summary>
        public string smIsLeaf { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public string smSort { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool smPassed { get; set; }

        /// <summary>
        /// 页面简介
        /// </summary>
        public string smBriefIntroduction { get; set; }
    }
}