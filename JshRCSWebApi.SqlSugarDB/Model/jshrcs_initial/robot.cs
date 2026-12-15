using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    public class robot: BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public robot()
        {

        }
        /// <summary>
        /// 机器人名称
        /// </summary>
        public string rName { get; set; }
        /// <summary>
        /// 机器人人IP
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// 机器人角度
        /// </summary>
        public System.Double? angle { get; set; }
        
        /// <summary>
        /// 机器人置信度
        /// </summary>
        public System.Double? confidence { get; set; }

        /// <summary>
        /// 机器人X坐标
        /// </summary>
        public System.Double? rX { get; set; }
        /// <summary>
        /// 机器人Y坐标
        /// </summary>
        public System.Double? rY { get; set; }
        public int rChargeValue { get; set; }

        /// <summary>
        /// 导航的状态  0 = NONE, 1 = WAITING(目前不可能出现该状态), 2 = RUNNING, 3 = SUSPENDED, 4 = COMPLETED, 5 = FAILED, 6 = CANCELED   
        /// </summary>
        public int rStatus { get; set; }

        /// <summary>
        /// 当前最近的站点
        /// </summary>
        public string rCurrentStation { get; set; }

        /// <summary>
        /// 路径颜色
        /// </summary>
        public string rPathColor { get; set; }

        /// <summary>
        /// 上一个最近的站点
        /// </summary>
        public string rLastStation { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string rNextStation { get; set; } = string.Empty;

        /// <summary>
        /// 分配的任务编号
        /// </summary>
        public string rTaskID { get; set; }

        /// <summary>
        /// 使用的地图
        /// </summary>
        public int rUsedMap { get; set;}

        /// <summary>
        /// 0表示手动 1 表示自动 
        /// </summary>
        public string rRunStatus {  get; set; }

        /// <summary>
        /// 导航方式 0 二维码  1 激光
        /// </summary>
        public string rNavStyle { get; set; }

        /// <summary>
        /// 0表示无报警，大于0有报警
        /// </summary>
        public int rAlarm {  get; set; }

        /// <summary>
        /// 场景Id
        /// </summary>
        public int? rSId { get; set; }
        /// <summary>
        /// 设备图片
        /// </summary>
        public string rImage { get; set; }
    }
}
