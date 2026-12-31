using Mc.PayCenter.Enum.FundOversea;
using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 资金出境申请记录返回参数
    /// </summary>
    public class GetFundOverseaRecordListResponse
    {

        /// <summary>
        ///资金出境记录列表
        /// </summary>
        public List<FundOverSeaRecordModel> FundOverSeaRecords { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount { get; set; }


    }

    /// <summary>
    /// 
    /// </summary>
    public class FundOverSeaRecordModel

    {
        /// <summary>
        /// 支付中心申请单号
        /// </summary>
        public string FundOverseaApplyRecordId { get; set; }
        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 业务出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }
        /// <summary>
        /// 业务单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 购汇时间
        /// </summary>
        public string ExchangeRateTime { get; set; }

        /// <summary>
        /// 预计购汇时间
        /// </summary>
        public string EstimateExchangeRateTime { get; set; }
        /// <summary>
        ///更新时间
        /// </summary>
        public string UpdateTime { get; set; }

        /// <summary>
        /// 资金出境状态,1:出境未申请，，2：出境受理，3：出境成功，4：出境失败，5：申请中
        /// </summary>
        public FundOverseaOrderState Status { get; set; }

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
        /// 出境状态描述
        /// </summary>
        public string StatusDesc { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 出境失败的原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 资金出境手续费人民币金额，单位：分
        /// </summary>
        public long Fee { get; set; }
        /// <summary>
        /// 汇率，标价币种与支付币种的兑换比例乘以10的8次方即为此值，例如美元兑换人民币的比例为6.5，则rate=650000000
        /// </summary>
        public long Rate { get; set; }
        /// <summary>
        /// 外币币种
        /// </summary>
        public int ForeignCurrency { get; set; }
        /// <summary>
        /// 真实出境外币金额
        /// </summary>
        public long ForeignAmount { get; set; }
        /// <summary>
        /// 外币单位转换率
        /// </summary>
        public int ForeignCurrencyConvertRate { get; set; }
        

        /// <summary>
        /// 手续费承担方,1:本商户号,2:服务商
        /// </summary>
        public ChargeBearerType ChargeBearerType { get; set; }
    }



}
