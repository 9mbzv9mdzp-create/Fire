using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    [SugarTable("transport_task")]
    public class TransportTask
    {
        /// <summary>
        /// 
        /// </summary>
        public TransportTask()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int TtId { get; set; }

        /// <summary>
        /// 运输任务编码
        /// </summary>
        public string TranTaskNo { get; set; }

        /// <summary>
        /// 被分配任务的车辆编码
        /// </summary>
        public string VehicleNo { get; set; }

        /// <summary>
        /// 运输任务优先级
        /// </summary>
        public int? TranPriority { get; set; }

        /// <summary>
        /// 运输任务类型
        /// </summary>
        public int? TranTaskType { get;set; }

        /// <summary>
        /// 运输任务状态
        /// </summary>
        public int? TranStatus { get; set; }

        /// <summary>
        /// 形势任务集合
        /// </summary>
        public string DriveTaskNos { get; set; }

        /// <summary>
        /// 任务开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 任务结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
