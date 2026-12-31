using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商家银行信息
    /// </summary>
    [DataContract]
    public class ShopBankDTO
    {
        /// <summary>
        /// 账户类型	 
        /// </summary>
        [DataMember(Name = "bankAccountType")]
        public int BankAccountType { get; set; }

        /// <summary>
        /// 开户银行		 
        /// </summary>
        [DataMember(Name = "accountBank")]
        public int AccountBank { get; set; }

        /// <summary>
        /// 开户名称		 
        /// </summary>
        [DataMember(Name = "accountName")]
        public string AccountName { get; set; }

        /// <summary>
        /// 开户银行省市编码【开户地址】		 
        /// </summary>
        [DataMember(Name = "bankAddressCode")]
        public string BankAddressCode { get; set; }

        /// <summary>
        /// 开户银行联行号【银行账号】
        /// </summary>
        [DataMember(Name = "bankBranchId")]
        public string BankBranchId { get; set; }

        #region 如果账户类型选择了其他银行 则展示如下信息
        /// <summary>
        /// 开户银行全称 （含支行)	bank_name	 
        /// </summary>
        [DataMember(Name = "bankName")]
        public string BankName { get; set; }

        /// <summary>
        /// 开户银行类型(非17家直连银行)
        /// </summary>
        [DataMember(Name = "bankInfoType")]
        public int BankInfoType { get; set; }

        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        [DataMember(Name = "accountNumber")]
        public string AccountNumber { get; set; }
        #endregion
    }
}
