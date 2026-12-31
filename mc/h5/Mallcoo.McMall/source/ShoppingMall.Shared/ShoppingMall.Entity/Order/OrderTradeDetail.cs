using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单交易单流水
    /// </summary>
    public class OrderTradeDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单交易单ID（OrderTrade.ID）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单交易单编号（OrderTrade.OrderTradeNo）
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 实际销售金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 实际抵扣积分
        /// </summary>
        public decimal TotalPoints { get; set; }

        /// <summary>
        /// 支付方式id（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 积分抵扣（true：使用了积分抵扣，false：没使用）
        /// </summary>
        public bool MemberPay { get; set; }

        /// <summary>
        /// 操作时间（付款/退款/……）
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 流水类别
        /// </summary>
        public TradePipelineType TradePipelineType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }
    }
}
