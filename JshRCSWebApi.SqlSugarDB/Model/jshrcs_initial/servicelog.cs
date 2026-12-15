using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicelog : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicelog()
        {
        }


        /// <summary>
        /// 日志类型!@#日志类型#@!
        /// </summary>
        public System.String slType { get; set; }

        /// <summary>
        /// 日志标题
        /// </summary>
        public System.String slTitle { get; set; }

        /// <summary>
        /// 操作内容
        /// </summary>
        public System.String slContent { get; set; }

        /// <summary>
        /// 操作表名
        /// </summary>
        public System.String slTableName { get; set; }

        /// <summary>
        /// 操作IP地址
        /// </summary>
        public System.String slIPAddress { get; set; }

        /// <summary>
        /// 运行时间
        /// </summary>
        public System.Int32? slElapsedTicks { get; set; }

    }
}