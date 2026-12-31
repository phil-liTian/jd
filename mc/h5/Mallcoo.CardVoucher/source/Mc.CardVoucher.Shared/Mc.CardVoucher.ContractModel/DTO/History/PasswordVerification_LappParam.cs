using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// C端口令核销接口参数
    /// </summary>
    public class PasswordVerification_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string mallName { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string vcode { get; set; }

        /// <summary>
        /// 口令
        /// </summary>
        public string password { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long uid { get; set; }

        /// <summary>
        /// 核销渠道
        /// </summary>
        public VerificationSource verificationSource { get; set; }
    }
}
