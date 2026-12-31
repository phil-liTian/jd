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
    public class ThirdPartyShopListModel
    {
        /// <summary>
        /// 第三方平台信息列表
        /// </summary>
        public List<ThirdPlatform> ThirdPlatformList { get; set; }

        /// <summary>
        /// 第三方开发者信息列表
        /// </summary>
        public List<ThirdDev> ThirdDevList { get; set; }

    }

    /// <summary>
    /// 第三方平台信息
    /// </summary>
    public class ThirdPlatform
    {
        /// <summary>
        /// 第三方平台ID
        /// </summary>
        public string PtfID { get; set; }

        /// <summary>
        /// 第三方平台商户ID
        /// </summary>
        public string PtfShopID { get; set; }
    }

    /// <summary>
    /// 第三方开发者信息
    /// </summary>
    public class ThirdDev
    {
        /// <summary>
        /// 第三方开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 第三方开发者商户ID
        /// </summary>
        public string DevShopID { get; set; }
    }

    /// <summary>
    /// 第三方商户信息
    /// </summary>
    public class GetThirdShopListResponse : ResponseModel<ThirdPartyShopListModel> { }

}
