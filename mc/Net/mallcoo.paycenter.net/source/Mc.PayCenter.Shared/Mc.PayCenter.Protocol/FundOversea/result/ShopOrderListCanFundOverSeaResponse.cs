using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using System.Collections.Generic;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 
    /// </summary>
    public class ShopOrderListCanFundOverSeaResponse
    {
        /// <summary>
        /// 是否启用资金出境
        /// </summary>
        public bool FundOverSeaEnabled { get; set; }

        /// <summary>
        /// 可出境资金单列表
        /// </summary>
        public List<OverSeaOrderDetail> CanOverSeaOrderList { get; set; }
    }

    /// <summary>
    /// 资金出境单详情
    /// </summary>
    public class OverSeaOrderDetail
    {
        /// <summary>
        ///资金出境订单号
        /// </summary>
        public string FundOverseaOrderId { get; set; }


        /// <summary>
        ///业务出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 业务名称
        /// </summary>
        public string AppName { get; set; }
        /// <summary>
        /// 业务Id
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        ///支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 商品的名称
        /// </summary>
        public string GoodsName { get; set; }

        /// <summary>
        ///业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 资金出境状态,0:全部状态,1:可申请出境，，2：已申请，处理中，3：出境成功，4：未解锁，5：未超过退款期限
        /// </summary>
        public QueryFundOverSeaStatus Status { get; set; }

        /// <summary>
        /// 出境状态描述
        /// </summary>
        public string StatusDesc { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 是否展示历史申请记录
        /// </summary>
        public bool CanShowHistoryApplyRecord { get; set; }
    }
}
