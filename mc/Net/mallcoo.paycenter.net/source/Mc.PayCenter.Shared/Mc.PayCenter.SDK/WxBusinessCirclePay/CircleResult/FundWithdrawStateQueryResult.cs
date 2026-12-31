using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 二级商户查询提现状态
    /// </summary>
    public class FundWithdrawStateQueryResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 电商平台商户号
        /// </summary>
        public string sp_mchid { get; set; }

        /// <summary>
        /// 提现单状态
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 微信支付提现单号
        /// </summary>
        public string withdraw_id { get; set; }

        /// <summary>
        /// 商户提现单号
        /// </summary>
        public string out_request_no { get; set; }

        /// <summary>
        /// 提现金额
        /// </summary>
        public long amount { get; set; }

        /// <summary>
        /// 发起提现时间
        /// </summary>
        public string create_time { get; set; }

        /// <summary>
        /// 提现状态更新时间
        /// </summary>
        public string update_time { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string reason { get; set; }

        /// <summary>
        /// 提现备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 银行备注
        /// </summary>
        public string bank_memo { get; set; }
    }
}
