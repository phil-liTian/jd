using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WarehousingRecord : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 仓库管理ID
        /// </summary>
        public long ShopStoreHouseID { get; set; }
        /// <summary>
        /// 存储方式ID【-1：前置仓；0：空；其他：仓库ID；】
        /// </summary>
        public long DepositTypeId { get; set; }
        /// <summary>
        /// 移库前存储方式ID【-1：前置仓；0：空；其他：仓库ID；】
        /// </summary>
        public long OldDepositTypeId { get; set; }
        /// <summary>
        /// 寄存方式名称
        /// </summary>
        public string DepositName { get; set; }
        /// <summary>
        /// 寄存方式名称
        /// </summary>
        public string OldDepositName { get; set; }
        /// <summary>
        /// 入库基础信息ID
        /// </summary>
        public long WarehousingInfoID { get; set; }
        /// <summary>
        /// 入库类型
        /// </summary>
        public int CheckType { get; set; }
        /// <summary>
        /// 日期戳[基础表日期戳]【从1970到当天日期天数】
        /// </summary>
        public long TimeStamp { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int BatchItem { get; set; }
        /// <summary>
        /// 酒标生成批次
        /// </summary>
        public string WineBatch { get; set; }
        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }
        /// <summary>
        /// 入库状态
        /// </summary>
        public int WarehousingStatus { get; set; }
        /// <summary>
        /// 商品码使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UseDate { get; set; }
        /// <summary>
        /// 是否盘点【true：已盘点；false：未盘点】
        /// </summary>
        public bool WhetherCheck { get; set; }
        /// <summary>
        /// 盘点时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CheckTime { get; set; }
        /// <summary>
        /// 入库时间【点击完成入库时间】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? WarehousingDate { get; set; }
        /// <summary>
        /// 出库时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExWarehouseDate { get; set; }
        /// <summary>
        /// 损耗时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LossDate { get; set; }
        /// <summary>
        /// 储存时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StorageDate { get; set; }
        /// <summary>
        /// 移库时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TransferDate { get; set; }
        /// <summary>
        /// 发货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendDate { get; set; }
        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }
        /// <summary>
        /// 风味
        /// </summary>
        public string WineRelish { get; set; }
        /// <summary>
        /// 损耗描述
        /// </summary>
        public string LossDesc { get; set; }
        /// <summary>
        /// 网格ID
        /// </summary>
        public long GridId { get; set; }
        /// <summary>
        /// 网格编号
        /// </summary>
        public string GridNum { get; set; }
        /// <summary>
        /// 货架编号
        /// </summary>
        public string ShelfNum { get; set; }
        /// <summary>
        /// 仓库编号
        /// </summary>
        public string WareHouseNum { get; set; }
        /// <summary>
        /// 网格ID【移库后出现】
        /// </summary>
        public long OldGridId { get; set; }
        /// <summary>
        /// 网格编号【移库后出现】
        /// </summary>
        public string OldGridNum { get; set; }
        /// <summary>
        /// 货架编号【移库后出现】
        /// </summary>
        public string OldShelfNum { get; set; }
        /// <summary>
        /// 仓库编号【移库后出现】
        /// </summary>
        public string OldWareHouseNum { get; set; }
        /// <summary>
        /// 储存结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StorageEndDate { get; set; }
        /// <summary>
        /// 电商订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// （拥有者）用户ID
        /// </summary>
        public string UserID { get; set; }
        /// <summary>
        /// 成本价
        /// </summary>
        public decimal CostPrice { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public long Status { get; set; }
        /// <summary>
        /// 无参构造
        /// </summary>
        public WarehousingRecord()
        {
            CheckType = 1;
            CreateTime = DateTime.Now;
            WarehousingStatus = 5;
            Status = 1;
        }


    }
}
