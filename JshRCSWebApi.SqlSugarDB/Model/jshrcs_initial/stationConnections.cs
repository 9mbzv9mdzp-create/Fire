using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    [SugarTable("station_connections")]
    public class StationConnections
    {
        /// <summary>
        /// 
        /// </summary>
        public StationConnections()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [SugarColumn(IsPrimaryKey = true,IsIdentity = true)]
        public int ID { get; set; }

        /// <summary>
        /// 所属场景
        /// </summary>
        public int sCSId { get;set; }   

        /// <summary>
        /// 起始站点
        /// </summary>
        public string SourceStationCode { get; set; }

        /// <summary>
        /// 目标站点
        /// </summary>
        public string TargetStationCode { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int? Weight { get; set; }
    }
}
