using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    [SugarTable("drive_task")]
    public class DriveTask
    {
        /// <summary>
        /// 
        /// </summary>
        public DriveTask()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int DtId { get; set; }

        /// <summary>
        /// 行驶任务序列号
        /// </summary>
        public int DriveSequenceNum { get; set; }

        /// <summary>
        /// 行驶任务编码
        /// </summary>
        public string DriveTaskNo { get; set; }

        /// <summary>
        /// 行驶任务状态
        /// </summary>
        public int? DriveTaskStatus { get; set; }
        /// <summary>
        /// 任务标识（1 真实任务 2 模拟任务）
        /// </summary>
        public int? DriveTaskFlag { get; set; }
        /// <summary>
        /// 任务类型（出入库任务/停靠任务/测试任务等）
        /// </summary>
        public int? DriveTaskType { get; set; }

        /// <summary>
        /// 行驶任务优先级
        /// </summary>
        public int? DriveTaskPriority { get; set; }

        /// <summary>
        /// 起始目标站点
        /// </summary>
        public string StartStationCode { get; set; }

        /// <summary>
        /// 结束目标站点
        /// </summary>
        public string EndStationCode { get; set; }

        /// <summary>
        /// 关联行驶任务IDS
        /// </summary>
        public string DriveStationIds { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
