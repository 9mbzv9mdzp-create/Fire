using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class scene : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public scene()
        {
        }


        /// <summary>
        /// 所属区域
        /// </summary>
        public System.Int32 sAId { get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        public System.String sName { get; set; }

        /// <summary>
        /// 场景类型（点阵图=1,网格图=2）
        /// </summary>
        public System.Int32? sType { get; set; }

        /// <summary>
        /// 当前场景的AGV小车数量
        /// </summary>
        public System.Int32? sVehicleCount { get; set; }

        /// <summary>
        /// 启发式算法
        /// </summary>
        public System.Int32? sHeuritic { get; set; }

        /// <summary>
        /// 多重线程计算，计算路径的线程数。
        /// </summary>
        public System.Int32? sThreadCount { get; set; }

        /// <summary>
        /// 比例系数（前端1px=实际距离1cm）
        /// </summary>
        public System.Int32? sScale { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public System.Int32? sWidth { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public System.Int32? sHeight { get; set; }

        /// <summary>
        /// 标定点,所有站点相对于标定点的参照点。
        /// </summary>
        public System.Int32? sFixedPoint { get; set; }

        /// <summary>
        /// 在点阵图中，自动搜寻连接的最大距离
        /// </summary>
        public System.Single? sScanMaxDistance { get; set; }

    }
}