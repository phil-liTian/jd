using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据用户账号信息 + 第三方商户外部编号 获取其对应的猫酷商户编号 出参
    /// </summary>
    public class GetShopIDByThirdCodeModel
    {
        /// <summary>
        /// 猫酷商户ID
        /// </summary>
        public long ShopID { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetShopIDByThirdCodeResponse : ResponseModel<GetShopIDByThirdCodeModel>{ }
}
