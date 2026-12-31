using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum.OffLine;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.OffLineModels
{
    [BsonIgnoreExtraElements]
    public class OffLineOrder:IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public int Amount { get; set; }
        public int TotalDiscount { get; set; }
        public List<CouponInfo> Coupons { get; set; } 
        public string DevelopShopId { get; set; }
        public string PosId { get; set; }
        public string MallCardNo { get; set; }
        /// <summary>
        /// 订单状态1.已生成 2.待支付 3.已取消 4.已支付 5.已退款
        /// </summary>
        public OrderState Status { get; set; }
        public string PosOrderId { get; set; }
        public int PayableAmount { get; set; }
        public int PaymentAmount { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 交易类型1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫）
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付渠道1.支付宝 2.微信支付 3.会员付 4.预付卡
        /// </summary>
        public int PayMethod { get; set; }
        public string TradeSerialNo { get; set; }
        public string CashierId { get; set; }
        public long MallId { get; set; }

        public OffLineOrder()
        {
            Coupons=new List<CouponInfo>();
        }
    }
    [BsonIgnoreExtraElements]
    public class CouponInfo
    {

        public string VCode { get; set; }
        public int DiscountAmount { get; set; }
    }
}
