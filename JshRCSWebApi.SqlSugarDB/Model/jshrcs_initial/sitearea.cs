using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class sitearea : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public sitearea()
        {
        }

        /// <summary>
        /// 所属场景（地图编号）
        /// </summary>
        public System.Int32 saSId { get; set; }

        /// <summary>
        /// 站点类型[SiteType.id]
        /// </summary>
        public System.Int32 saSTId { get; set; }

        /// <summary>
        /// 站点编码
        /// </summary>
        public System.String saCode { get; set; }

        /// <summary>
        /// X坐标(图像坐标)
        /// </summary>
        public System.Int32? saX { get; set; }

        /// <summary>
        /// Y坐标(图像坐标)
        /// </summary>
        public System.Int32? saY { get; set; }

        /// <summary>
        /// X实际坐标（现实所在的具体位置）
        /// </summary>
        public System.Single? saWorldX { get; set; }

        /// <summary>
        /// Y实际坐标（现实所在的具体位置）
        /// </summary>
        public System.Single? saWorldY { get; set; }
    
        /// <summary>
        /// 状态(1=空闲、2=占用）
        /// </summary>
        public System.Int32? saStatus { get; set; }

        /// <summary>
        /// 当前设备
        /// </summary>
        public string saPresentEquipment { get; set; }

        /// <summary>
        /// 是否为障碍物
        /// </summary>
        public bool sIsWall { get; set; }

        /// <summary>
        /// 节点别称
        /// </summary>
        public string sNodeName { get; set; } = string.Empty;
    }
}