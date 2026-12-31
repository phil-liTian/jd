using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.Custom.Entity.ZhongDaGuoJi
{
    /// <summary>
    /// 中大国际 券兑换记录
    /// </summary>
    public class ZDGJCouponExchange : LBaseMPEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public ZDGJCouponExchange()
        {
            IsDel = false;
        }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 第三方编号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 消耗积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeTime { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public string CouponType { get; set; }
        /// <summary>
        /// 兑换结果
        /// </summary>
        public bool ExchangeResult { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string Exception { get; set; }
    }
}
