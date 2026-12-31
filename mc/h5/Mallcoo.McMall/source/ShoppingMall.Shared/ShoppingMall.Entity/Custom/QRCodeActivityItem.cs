using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    ///  私定二维码活动Item
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QRCodeActivityItem : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 活动ID
        /// </summary>
        public long QRCodeActivityID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券类型 描述
        /// </summary>
        public string CouponTypeDesc { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutInID { get; set; }

        /// <summary>
        /// 投放数量
        /// </summary>
        public long StockCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public long StockOverCount { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        public QRCodeActivityItem() {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
