using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 查询修改结算信息返回结果集
    /// </summary>
    public class CircleQuerySettleMentResult: WxBusinessCircleApplyBaseResult
    {
        /// <summary>
        /// 账户类型		
        /// </summary>
        [HttpParam("account_type")]
        public string account_type { get; set; }
        /// <summary>
        /// 开户银行		
        /// </summary>
        [HttpParam("account_bank")]
        public string account_bank { get; set; }
        /// <summary>
        /// 开户银行全称（含支行)	
        /// </summary>
        [HttpParam("bank_name")]
        public string bank_name { get; set; }

        /// <summary>
        /// 开户银行联行号			
        /// </summary>
        [HttpParam("bank_branch_id")]
        public string bank_branch_id { get; set; }
        /// <summary>
        /// 银行账号			
        /// </summary>
        [HttpParam("account_number")]
        public string account_number { get; set; }
        /// <summary>
        /// 汇款验证结果		
        /// </summary>
        [HttpParam("verify_result")]
        public string verify_result { get; set; }
    }
}
