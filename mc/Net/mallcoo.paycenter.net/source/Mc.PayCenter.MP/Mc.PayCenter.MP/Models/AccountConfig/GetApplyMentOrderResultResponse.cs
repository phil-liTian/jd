using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    public class GetApplyMentOrderResultResponse : ResponseModelOld<GetApplyMentOrderResultModel>
    {

    }

    public class GetApplyMentOrderResultModel
    {

        /// <summary>
        /// 法人验证链接获取签约地址
        /// </summary>
        public string QrUrl { get; set; }

        /// <summary>
        /// 账户验证截止时间		
        /// </summary>
        public string VerifyExpireTime { get; set; }

        /// <summary>
        /// 付款户名	
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 付款卡号	
        /// </summary>
        public string AccountNo { get; set; }
        /// <summary>
        /// 需要汇款的金额(单位：分)。	
        /// </summary>
        public decimal PayAmount { get; set; }

        /// <summary>
        /// 收款卡号		
        /// </summary>
        public string DestinationAccountNumber { get; set; }
        /// <summary>
        /// 收款户名		
        /// </summary>
        public string DestinationAccountName { get; set; }

        /// <summary>
        /// 开户银行		
        /// </summary>
        public string DestinationAccountBank { get; set; }
        /// <summary>
        /// 省市信息		
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 备注信息		
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 汇款截止时间		
        /// </summary>
        public string Deadline { get; set; }


        /// <summary>
        ///汇款户名	
        /// </summary>
        public string PaymentAccountName { get; set; }

        /// <summary>
        ///汇款账号
        /// </summary>
        public string PaymentAccount { get; set; }

    }
}