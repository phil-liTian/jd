using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{

    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class ShopInfoModel
    {
        /// <summary>
        /// 该商户在猫酷系统中的唯一编号(与 crmShopID、devShopID 三选一)
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号 shopCode(与 shopID、devShopID 三选一)
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 第三方开发者信息列表
        /// </summary>
        public List<string> DevShopIDList { get; set; }

    }

    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class GetShopInfoModelResponse : ResponseModel<ShopInfoModel> { }

}
