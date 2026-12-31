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
    public class GetShopIDListByThirdParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方平台ID
        /// </summary>
        public string TPSTID { get; set; }

    }
    
    public class GetShopIdListByThirdAndCodeParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public string ThirdPartyCode { get; set; }

        /// <summary>
        /// 第三方平台ID
        /// </summary>
        public string TPSTID { get; set; }

    }
}
