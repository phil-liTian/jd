using Mc.Tuan.Entity.Tuan;

namespace Mc.Tuan.Entity.ViewModels
{
    public class ShareProfitListViewModel:TuanShareDetail
    {
        /// <summary>
        ///分账状态
        /// </summary>
        public string ShareStatusDesc { get; set; }
        /// <summary>
        /// 是否可提现
        /// </summary>
        public string WithdrawStatusDesc { get; set; }

        /// <summary>
        /// 券状态
        /// </summary>
        public string CouponStatusDesc { get; set; }

        /// <summary>
        ///下单时间
        /// </summary>
        public string OrderTimeDesc { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTimeDesc { get; set; }

        /// <summary>
        /// 分账完成时间
        /// </summary>
        public string ShareSuccessTimeDesc { get; set; }

        /// <summary>
        /// 商户分账（元）
        /// </summary>
        public string ShareAmountFaceValue { get; set; }

        /// <summary>
        /// 券单价（元）
        /// </summary>
        public string CouponAmountFaceValue { get; set; }

        /// <summary>
        /// 商场抽佣金额（元）
        /// </summary>
        public string MallCommissionAmountFaceValue { get; set; }

        /// <summary>
        /// 商场抽佣比例描述
        /// </summary>
        public string MallCommissionRateDesc { get; set; }

        /// <summary>
        /// 是否有退款
        /// </summary>
        public string RefundDesc { get; set; }


    }
}
