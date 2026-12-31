using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 修改结算信息
    /// </summary>
    public class CircleModifySettlementRequest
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
        /// 开户银行省市编码	
        /// </summary>
        [HttpParam("bank_address_code")]
        public string bank_address_code { get; set; }
        /// <summary>
        /// 开户银行全称（含支行）	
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
        /// 加载数据
        /// </summary>
        /// <param name="requestData"></param>
        /// <param name="account"></param>
        public CircleModifySettlementRequest(Protocol.ModifySettleMentRequest requestData, WxBusinessApplyAccount account)
        {

            string payPubliceKey = "";
            if (account.IsUsePayPub && !string.IsNullOrEmpty(account.PlatformPayPublicKey))
            {
                payPubliceKey = account.PlatformPayPublicKey;
            }


            if (requestData.account_type == Enum.ShopPayAccount.BankAccountType.PrivateAccount)
            {
                account_type = "ACCOUNT_TYPE_PRIVATE";
            }
            else if (requestData.account_type == Enum.ShopPayAccount.BankAccountType.PublicAccount)
            {
                account_type = "ACCOUNT_TYPE_BUSINESS";
            }
            //开户银行
            account_bank = requestData.account_bank.Description();
            //
            bank_address_code = requestData.bank_address_code;
            if (requestData.account_bank == Enum.ShopPayAccount.BankType.OtherBank)
            {
                if (requestData.BankInfoType == Enum.ShopPayAccount.BankInfoType.BankName)
                {
                    bank_name = requestData.bank_name;
                    bank_branch_id = null;
                }
                else if (requestData.BankInfoType == Enum.ShopPayAccount.BankInfoType.BankBranchId)
                {
                    bank_branch_id = requestData.bank_branch_id;
                    bank_name = null;
                }
            }
            else
            {
                bank_name = null;
                bank_branch_id = null;

            }
            //敏感数据加密
            account_number = WxRsaEncryptUtil.RSAEncryptByType(requestData.account_number, account.PlatformCert, payPubliceKey, account.IsUsePayPub);
        }
    }
}
