using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 合单支付的下单请求地址
    /// </summary>
    public class CombineOrderRequest : PayOrderRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string CombineOrderNo { get; set; }

        /// <summary>
        /// 支付总金额
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// 支付单列表
        /// </summary>
        public List<SubPaymentOrderModel> PaymentOrderList { get; set; }

        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public new string GetSearchKey()
        {
            return CombineOrderNo;
        }
    }

    /// <summary>
    /// 订单
    /// </summary>
    public class SubPaymentOrderModel
    {
        /// <summary>
        /// 商户订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商户ID，支持通过shopid自动定位到商户号
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 订单商户号
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 订单标题
        /// </summary>
        public string OrderDes { get; set; }

        /// <summary>
        /// 分账相关描述
        /// </summary>
        public SharingDataExtend SharingDataExtend { get; set; }

        /// <summary>
        /// 补差相关描述
        /// </summary>
        public SubsidyDataExtend SubsidyDataExtend { get; set; }

        /// <summary>
        /// 资金出境相关描述
        /// </summary>
        public FundOverseaDataExtend FundOverseaDataExtend { get; set; }
    }

    /// <summary>
    /// 分账信息扩展字段
    /// </summary>
    public class SharingDataExtend
    {
        /// <summary>
        /// 分账信息
        /// </summary>
        public List<SharingData> SharingData { get; set; }

        /// <summary>
        /// 是否要进行分账
        /// </summary>
        public bool NeedShare { get; set; }

        /// <summary>
        /// 是否要冻结
        /// </summary>
        public bool NeedFreeze { get; set; }
        /// <summary>
        /// 是否要异步分账，如需异步分账，请设置为true
        /// </summary>
        public bool NeedAsyncShare { get; set; }

        /// <summary>
        /// 只要抽佣冻结
        /// </summary>
        public bool NeedCommissionFreeze { get; set; }

        /// <summary>
        /// 只要收款冻结
        /// </summary>
        public bool NeedShopPaymentFreeze { get; set; }
    }

    /// <summary>
    /// 补差信息扩展字段
    /// </summary>
    public class SubsidyDataExtend
    {
        /// <summary>
        /// 补差金额,只有当需要补差的时候才能传入这个字段
        /// </summary>
        public decimal SubsidyAmount { get; set; }

        /// <summary>
        /// 是否要补差，注意这个字段如果传是
        /// </summary>
        public bool NeedSubsidy { get; set; }

        /// <summary>
        /// 是否要冻结
        /// </summary>
        public bool NeedSubsidyFreeze { get; set; }

        /// <summary>
        /// 补差描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 补差金额来源业务
        /// </summary>
        public SubsidyBusiness SubsidyBusiness { get; set; }

    }

    /// <summary>
    /// 分账信息
    /// </summary>
    public class SharingData
    {
        /// <summary>
        /// 分账方商户ID,UNDO  商户ID类型不对，是否调整
        /// </summary>
        public string SubMchId { get; set; }

        /// <summary>
        /// 分账方分账金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 分账描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 分账类型
        /// </summary>
        public ProfitShareType Type { get; set; }

        /// <summary>
        /// 分帐方商户Id，和店铺ID二选一，优先使用ShopId
        /// </summary>
        public long MchId { get; set; }
        /// <summary>
        /// 商户ID，支持通过shopid自动定位到商户号
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成
        /// </summary>
        public string ShareOrderNo { get; set; }
    }

    /// <summary>
    /// 资金出境信息扩展字段
    /// </summary>
    public class FundOverseaDataExtend
    {
        /// <summary>
        /// 需要出境
        /// </summary>
        public bool NeedFundOversea { get; set; }
    }

}
