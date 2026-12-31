using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Enum;

namespace Mc.Tuan.API.ContractModel.Order
{

    /// <summary>
    /// 订单详情响应
    /// </summary>
    public class OrderDetailResponse
    {
        public OrderDetailModel Order { get; set; }
    }

    /// <summary>
    /// 订单详情实体
    /// </summary>
    public class OrderDetailModel
    {
        /// <summary>
        /// 订单号（支付单号）
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 订单名称
        /// </summary>
        public string OrderName { get; set; }

        /// <summary>
        /// 订单实付金额
        /// </summary>
        public decimal PayCash { get; set; }
        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal UsedScore { get; set; }

        #region 买家信息

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }

        #endregion

        /// <summary>
        /// 创建时间戳
        /// </summary>
        public long CreateTimestamp { get; set; }
        /// <summary>
        ///支付时间戳
        /// </summary>
        public long PayTimestamp { get; set; }

        #region 状态
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 现金支付状态
        /// </summary>
        public MoneyPayStatus CashPayStatus { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        ///拼单状态
        /// </summary>
        public GroupStatus GroupStatus { get; set; }
        /// <summary>
        /// 积分扣减状态
        /// </summary>
        public OrderResourceStatus ScoreStatus { get; set; }
        #endregion


        #region 拓展
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }
        /// <summary>
        /// 购买数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }
        /// <summary>
        /// 总价
        /// </summary>
        public decimal TotalPrice { get; set; }
        #endregion

        /// <summary>
        /// 退款单单号
        /// </summary>
        public string RefundOrderId { get; set; } = "";
    }
}
