using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    public class FundWithdrawRequest
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 商户提现单号
        /// </summary>
        public string out_request_no { get; set; }

        /// <summary>
        /// 提现金额
        /// </summary>
        public long amount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

        /// <summary>
        /// 银行附言
        /// </summary>
        public string bank_memo { get; set; }
    }
}
