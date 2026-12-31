using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 新增第三方商户入参
    /// </summary>
    public class AddThirdPartyShopCodeParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填项】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方类型 1、开发者  2、平台
        /// </summary>
        public string ThirdPartyType { get; set; }

        /// <summary>
        /// 第三方系统类型ID(开发者ID可转long类型，平台ID为string类型)
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方商户代码
        /// </summary>
        public string ThirdPartyCode { get; set; }


    }
}
