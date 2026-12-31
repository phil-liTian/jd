using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    public class CouponUseRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 无参构造方法
        /// </summary>
        public CouponUseRecord() { 
        
        }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="giftId"></param>
        /// <param name="uid"></param>
        /// <param name="couponCode"></param>
        public CouponUseRecord(long mallID, long giftId, long uid, string couponCode,long orderId)
        {
            MallID = mallID;
            UID = uid;
            CouponCode = couponCode;
            GiftID = giftId;
            CreateTime = DateTime.Now;
            OrderId = orderId;
            Status = 1;
        }
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long GiftID { get; set; }
        /// <summary>
        /// 券code
        /// </summary>
        public string CouponCode { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderId { get; set; }
        /// <summary>
        /// 1：正常
        /// -1：回滚
        /// </summary>
        public int? Status { get; set; }
    }
}
