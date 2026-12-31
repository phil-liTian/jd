using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{

    /// <summary>
    /// 二维码 分配与领取记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QRRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 唯一码 用户生成二维码
        /// </summary>
        public string UniqueCode{get;set; }

        /// <summary>
        /// 订单类型 1 邮寄单 2 出库单
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public long COrderDetailID { get; set; }


        /// <summary>
        /// 关联商品明细ID
        /// </summary>
        public long COrderSkuID { get; set; }

        /// <summary>
        /// 下单人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 领取人ID
        /// </summary>
        public long ReceiveUID { get; set; }

        /// <summary>
        /// 领取人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public QRRecordStatus RecordStatus { get; set; }

        /// <summary>
        ///
        /// </summary>
        public QRRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            RecordStatus = QRRecordStatus.UnReceive;
        }

        public QRRecord(long mallId,int type,string opeartorName,long opeartorID) {
            Type = type;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Updator = opeartorName;
            UpdatorID = opeartorID;
            Creator = opeartorName;
            CreatorID = opeartorID;
            MallID = mallId;
            RecordStatus = QRRecordStatus.UnReceive;
        }
    }
}
