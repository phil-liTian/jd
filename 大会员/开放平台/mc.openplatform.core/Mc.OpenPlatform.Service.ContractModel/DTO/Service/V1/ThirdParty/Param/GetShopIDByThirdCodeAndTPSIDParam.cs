using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据商场ID  第三方平台ID  第三方商户编号 获取其对应的猫酷商户编号 入参
    /// </summary>
    public class GetShopIDByThirdCodeAndTPSIDParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方平台编号【必填】
        /// </summary>
        public string TPSID { get; set; }

        /// <summary>
        /// 第三方商户外部编号【必填】
        /// </summary>
        public string ThirdPartyCode { get; set; }
    }
}
