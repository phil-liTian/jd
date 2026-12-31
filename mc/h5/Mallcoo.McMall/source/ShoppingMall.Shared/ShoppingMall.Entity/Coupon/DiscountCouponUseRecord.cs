using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Coupon
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountCouponUseRecord : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        ///// <summary>
        ///// 商户ID
        ///// </summary>
        //public long ShopID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        public List<CouponInfo> CouponList { get; set; }

        ///// <summary>
        ///// 券编号=卡券模板编号RuleNo
        ///// </summary>
        //public string CouponCode { get; set; }

        ///// <summary>
        ///// 券码
        ///// </summary>
        //public string VCode { get; set; }

        //public long ShopID { get; set; }

        ///// <summary>
        ///// 券抵扣金额（分）
        ///// </summary>
        //public double CouponFreeAmount { get; set; }

        ///// <summary>
        ///// 是否支持叠加 默认false
        ///// </summary>
        //public bool IsFold { get; set; }

        /// <summary>
        /// 优惠项标识 （叠加券11，非叠加券12）
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 是否使用 0|未使用，1|已使用
        ///// </summary>
        //public int UseState { get; set; }

        ///// <summary>
        ///// 修改时间
        ///// </summary>
        //[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        //public DateTime UpdateTime { get; set; }

        public DiscountCouponUseRecord()
        {
            CreateTime = DateTime.Now;
        }

        public DiscountCouponUseRecord(long mallID, string orderTradeNo, long uid, List<CouponInfo> couponList)
        {
            MallID = mallID;
            OrderTradeNo = orderTradeNo;
            UID = uid;
            CouponList = couponList;
            //UseState = 0;
            CreateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 券信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponInfo
    {
        /// <summary>
        /// 券编号=卡券模板编号RuleNo (如果是集团券 那么就是集团券模板编号)
        /// </summary>
        public string CouponCode { get; set; }

        //
        // 摘要:
        //     券投放ID
        public long PICMID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        public long ShopID { get; set; }

        ///// <summary>
        ///// 券抵扣金额（分）
        ///// </summary>
        //public double CouponFreeAmount { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int Type { get; set; }
        
        /// <summary>
        /// 实际使用的券模板编号
        /// </summary>
        public string UseCouponCode { get; set; }
    }
}
