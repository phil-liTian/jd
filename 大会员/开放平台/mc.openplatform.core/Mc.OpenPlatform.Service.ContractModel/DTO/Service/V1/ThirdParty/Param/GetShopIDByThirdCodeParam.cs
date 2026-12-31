using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户编号 入参
    /// </summary>
    public class GetShopIDByThirdCodeParam : BaseParam
    {
        /// <summary>
        /// 公钥【非必填，用于校验公钥正确性】
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// AppID【必填项】
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 第三方商户外部编号【必填】
        /// </summary>
        public string TPSCCode { get; set; }
    }
}
