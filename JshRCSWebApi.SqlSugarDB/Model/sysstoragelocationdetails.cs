using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
using System;

namespace JshRCSWebApi.SqlSugarDB.Model
{


    [SugarTable("sysstoragelocationdetails")]
    public class Sysstoragelocationdetails
    {
        /// <summary>
        /// 编号
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ID", IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }

        /// <summary>
        /// 区域ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSAID")]
        public int SsldSAID { get; set; }

        /// <summary>
        /// 巷道ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSANAID")]
        public int SsldSANAID { get; set; }

        /// <summary>
        /// 库位面
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSANFID")]
        public int SsldSANFID { get; set; }

        /// <summary>
        /// 库位行
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldCol")]
        public int SsldCol { get; set; }

        /// <summary>
        /// 库位列
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldRow")]
        public int SsldRow { get; set; }

        /// <summary>
        /// 库位编号
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldCode")]
        public string SsldCode { get; set; }

        /// <summary>
        /// 库位可用状态[0:禁用(不可取放)/1:只可取/2:只可放/3:可用]
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldAvailable")]
        public int SsldAvailable { get; set; }

        /// <summary>
        /// 库位取放状态[1:可取/2:可放/3:工作中/4预放]
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldStoreStatus")]
        public int SsldStoreStatus { get; set; }

        /// <summary>
        /// 库位状态（对应字典中的数字）
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldTypeStatus")]
        public int SsldTypeStatus { get; set; }

        /// <summary>
        /// 物料ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSIID")]
        public int SsldSIID { get; set; }

        /// <summary>
        /// 托盘ID
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSTID")]
        public int SsldSTID { get; set; }

        /// <summary>
        /// 托盘编码
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSTCode")]
        public string SsldSTCode { get; set; }

        /// <summary>
        /// 入库时间/取放时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldWarehouseEntryTime")]
        public DateTime? SsldWarehouseEntryTime { get; set; }

        /// <summary>
        /// 取放盘请求(0：无请求 1：请求取 2：请求放 11：取盘中 12：放盘中 21：取盘完成 22：放盘完成)
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldGetPutReq")]
        public int SsldGetPutReq { get; set; }

        /// <summary>
        /// 请求时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldReqTime")]
        public DateTime? SsldReqTime { get; set; }

        /// <summary>
        /// 取放盘回应(0：无回应 1：允许取 2：允许放)
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldGetPutAns")]
        public int SsldGetPutAns { get; set; }

        /// <summary>
        /// 应答时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldAnsTime")]
        public DateTime? SsldAnsTime { get; set; }

        /// <summary>
        /// 开始时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldStartTime")]
        public DateTime? SsldStartTime { get; set; }

        /// <summary>
        /// 静置时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldSetTime")]
        public int SsldSetTime { get; set; }

        /// <summary>
        /// 工艺注解
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldFloorDescription")]
        public string SsldFloorDescription { get; set; }

        /// <summary>
        /// 取的优先级
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldGetMacPriority")]
        public int SsldGetMacPriority { get; set; }

        /// <summary>
        /// 放的优先级
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldPutMacPriority")]
        public int SsldPutMacPriority { get; set; }

        /// <summary>
        /// 库位异常状态（0：代表无异常）
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldErrHandle")]
        public int SsldErrHandle { get; set; }

        /// <summary>
        /// 禁用备注
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldRemarks")]
        public string SsldRemarks { get; set; }

        /// <summary>
        /// 层时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldTierTime")]
        public DateTime? SsldTierTime { get; set; }

        /// <summary>
        /// 在线时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ssldOnlineTime")]
        public DateTime? SsldOnlineTime { get; set; }

        /// <summary>
        /// 创建人
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "CreateBy")]
        public int CreateBy { get; set; }

        /// <summary>
        /// 创建时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "CreateTime")]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ModifyBy")]
        public int ModifyBy { get; set; }

        /// <summary>
        /// 修改时间
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "ModifyTime")]
        public DateTime ModifyTime { get; set; }

        /// <summary>
        /// 是否删除
        /// 默认值:
        ///</summary>
        [SugarColumn(ColumnName = "IsDeleted")]
        public bool IsDeleted { get; set; }
    }

}
