using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 进件状态查询响应基类参数
    /// </summary>
    public class CircleApplyMentStateQueryResult: WxBusinessCircleApplyBaseResult
    {
        /// <summary>
        /// 申请状态	
        /// </summary>
        [HttpParam("applyment_state")]
        public string applyment_state { get; set; }
        /// <summary>
        /// 申请状态描述	
        /// </summary>
        [HttpParam("applyment_state_desc")]
        public string applyment_state_desc { get; set; }
        /// <summary>
        /// 签约链接	
        /// </summary>
        [HttpParam("sign_url")]
        public string sign_url { get; set; }
        /// <summary>
        /// 电商平台二级商户号	
        /// </summary>
        [HttpParam("sub_mchid")]
        public string sub_mchid { get; set; }
        /// <summary>
        /// 法人验证链接	
        /// </summary>
        [HttpParam("legal_validation_url")]
        public string legal_validation_url { get; set; }

        /// <summary>
        /// 业务申请编号	
        /// </summary>
        [HttpParam("out_request_no")]
        public string out_request_no { get; set; }

        /// <summary>
        /// 微信支付申请单号	
        /// </summary>
        [HttpParam("applyment_id")]
        public string applyment_id { get; set; }

        /// <summary>
        /// 汇款账户验证信息	
        /// </summary>
        [HttpParam("audit_detail")]
        public List<CirlceAuditResultDetail> audit_detail { get; set; }

        /// <summary>
        /// 汇款账户验证信息	
        /// </summary>
        [HttpParam("account_validation")]
        public CircleAccountValidationInfo account_validation { get; set; }
    }

    /// <summary>
    /// 驳回原因详情
    /// </summary>
    public class CirlceAuditResultDetail
    {
        /// <summary>
        /// 参数名称	
        /// </summary>
        [HttpParam("param_name")]
        public string param_name { get; set; }

        /// <summary>
        /// 驳回原因	
        /// </summary>
        [HttpParam("reject_reason")]
        public string reject_reason { get; set; }
    }
    /// <summary>
    /// 汇款账户验证信息
    /// </summary>
    public class CircleAccountValidationInfo
    {
        /// <summary>
        /// 付款户名	
        /// </summary>
        [HttpParam("account_name")]
        public string account_name { get; set; }

        /// <summary>
        /// 付款卡号	
        /// </summary>
        [HttpParam("account_no")]
        public string account_no { get; set; }
        /// <summary>
        /// 汇款金额 	
        /// </summary>
        [HttpParam("pay_amount")]
        public string pay_amount { get; set; }

        /// <summary>
        /// 收款卡号		
        /// </summary>
        [HttpParam("destination_account_number")]
        public string destination_account_number { get; set; }
        /// <summary>
        /// 收款户名		
        /// </summary>
        [HttpParam("destination_account_name")]
        public string destination_account_name { get; set; }

        /// <summary>
        /// 开户银行		
        /// </summary>
        [HttpParam("destination_account_bank")]
        public string destination_account_bank { get; set; }
        /// <summary>
        /// 省市信息		
        /// </summary>
        [HttpParam("city")]
        public string city { get; set; }

        /// <summary>
        /// 备注信息		
        /// </summary>
        [HttpParam("remark")]
        public string remark { get; set; }
        /// <summary>
        /// 汇款截止时间		
        /// </summary>
        [HttpParam("deadline")]
        public string deadline { get; set; }

    }
}
