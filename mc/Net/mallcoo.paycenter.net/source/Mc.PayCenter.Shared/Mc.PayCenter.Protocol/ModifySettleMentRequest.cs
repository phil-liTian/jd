using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 修改结算信息请求体
    /// </summary>
    public class ModifySettleMentRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户支付账号Id
        /// </summary>
        public long ShopAccountId { get; set; }

        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }
        /// <summary>
        /// 开户名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 特约商户号
        /// </summary>
        public string sub_mchid { get; set; }
        /// <summary>
        /// 账户类型	
        /// </summary>
        public BankAccountType account_type { get; set; }
        /// <summary>
        /// 开户银行	
        /// </summary>
        public BankType account_bank { get; set; }
        /// <summary>
        /// 开户银行省市编码	
        /// </summary>
        public string bank_address_code { get; set; }

        /// <summary>
        /// 开户银行类型(非17家直连银行)
        /// </summary>
        public BankInfoType BankInfoType { get; set; }
        /// <summary>
        /// 开户银行全称（含支行）	
        /// </summary>
        public string bank_name { get; set; }
        /// <summary>
        /// 开户银行联行号	
        /// </summary>
        public string bank_branch_id { get; set; }
        /// <summary>
        /// 银行账号	
        /// </summary>
        public string account_number { get; set; }
    }
}
