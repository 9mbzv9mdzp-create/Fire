using Npgsql.TypeHandlers.NetworkHandlers;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JshRCSWebApi.SqlSugarDB.Model.jshrcs_initial
{
    [SugarTable("other_device")]
    public class OtherDevice
    {
        public OtherDevice()
        {
        }

        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int DeviceId { get; set; }   

        /// <summary>
        /// 所属场景ID
        /// </summary>
        public int? DSId { get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get;set; }

        /// <summary>
        /// 设备Ip
        /// </summary>
        public string DeviceIPAddress { get; set; }

        /// <summary>
        /// 设备屏幕X坐标
        /// </summary>
        public float? DX { get; set; }


        /// <summary>
        /// 设备屏幕Y坐标
        /// </summary>
        public float? DY { get; set; }  

        /// <summary>
        /// 设备图像
        /// </summary>
        public string DeviceImage { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>

        public int CreateBy { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public int ModifyBy { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>

        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>

        public DateTime? ModifyTime { get; set;}
    }
}
