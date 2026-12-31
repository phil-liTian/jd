using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据第三方平台ID获取商户ID列表
    /// </summary>
    public class ThirdPartyShopCodeModelV2
    {
        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 第三方商户ID
        /// </summary>
        public string ShopCode { get; set; }
        
        public long MallID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetShopIDListByThirdResponseV2 : ResponseModel<List<ThirdPartyShopCodeModelV2>> { }
}
