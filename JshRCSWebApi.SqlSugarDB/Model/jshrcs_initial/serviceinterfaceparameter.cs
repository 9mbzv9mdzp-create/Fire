using SqlSugar;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    /// <summary>
    /// 
    /// </summary>
    public class serviceinterfaceparameter : BaseEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public serviceinterfaceparameter()
        {
        }

        /// <summary>
        /// 接口名称
        /// </summary>
        public System.String sipName { get; set; }

        /// <summary>
        /// 接口URL
        /// </summary>
        public System.String sipPath { get; set; }

        /// <summary>
        /// 接口请求类型!@#接口请求#@!
        /// </summary>
        public System.String sipRequestType { get; set; }

        /// <summary>
        /// 接口参数
        /// </summary>
        public System.String sipParameter { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public System.Boolean? sipPassed { get; set; }

    }
}