using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class task : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public task()
        {
        }

        /// <summary>
        /// 任务编码
        /// </summary>
        public string tCode { get; set; } 

        /// <summary>
        /// 所属场景
        /// </summary>
        public System.Int32 tSId { get; set; }

        /// <summary>
        /// 任务标题
        /// </summary>
        public System.String tTitle { get; set; }

        /// <summary>
        /// 任务描述（自动、手动、超时、终止任务等记录）
        /// </summary>
        public System.String tDescription { get; set; }


        /// <summary>
        /// 任务状态（1:执行中、2:已结束）
        /// </summary>
        public string tStatus { get; set; }


        /// <summary>
        /// 取货站点位(关联[SiteArea.ID])
        /// </summary>
        public string tPickupPoint { get; set; }

        /// <summary>
        /// 目标站点位(关联[SiteArea.ID])
        /// </summary>
        public string tTargetPoint { get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        public System.Int32 tPriority { get; set; }

        ///// <summary>
        ///// 任务执行时间
        ///// </summary>
        //public System.DateTime? tStartDate { get; set; }

        ///// <summary>
        ///// 任务结束时间（充电和待命不需要填写或者填写开始时间）
        ///// </summary>
        //public System.DateTime? tEndDate { get; set; }


    }
}