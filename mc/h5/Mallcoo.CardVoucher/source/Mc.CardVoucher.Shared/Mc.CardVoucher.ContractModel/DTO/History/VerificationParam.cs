using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 核销接口参数
    /// </summary>
    public class VerificationParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 核销商户ID【商户核销必传】
        /// </summary>
        public long operatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称【商户核销必传】
        /// </summary>
        public string operatorShopName { get; set; }

        /// <summary>
        /// 核销商场ID【商场核销必传】
        /// </summary>
        public long operatorMallID { get; set; }

        /// <summary>
        /// 核销商场名称【商场核销必传】
        /// </summary>
        public string operatorMallName { get; set; }

        /// <summary>
        /// 核销人ID【商户和商场核销必传】
        /// </summary>
        public long operatorID { get; set; }

        /// <summary>
        /// 核销人名称【商户和商场核销必传】
        /// </summary>
        public string operatorName { get; set; }

        /// <summary>
        /// 验证码【必传】
        /// </summary>
        public string vcode { get; set; }

        /// <summary>
        /// 手机号【预留】
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 核销渠道【必传】
        /// </summary>
        public VerificationSource verificationSource { get; set;}
    }
}
