using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class servicedictionaries : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public servicedictionaries()
        {
        }


        /// <summary>
        /// Key值
        /// </summary>
        public System.String sdKey { get; set; }

        /// <summary>
        /// Value值
        /// </summary>
        public System.String sdValue { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public System.Boolean? sdPassed { get; set; }

    }
}