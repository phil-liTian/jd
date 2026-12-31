using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ConsumeCouponInfo : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public long UID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double TradeAmount { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }

        #region 券信息
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券名
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double? Deductible { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double? CouponAmount { get; set; }
        public int CouponStatus { get; set; }
        #endregion

        #region 核销商户
        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? VerifyTime { get; set; }
        #endregion

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
