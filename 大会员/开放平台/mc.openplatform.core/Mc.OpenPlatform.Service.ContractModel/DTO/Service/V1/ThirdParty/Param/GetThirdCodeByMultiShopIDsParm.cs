using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty
{
    /// <summary>
    /// 根据商场ID，多个商户ID，开发者ID获取第三方ID
    /// </summary>
    public class GetThirdCodeByMultiShopIDsParm : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 多个商户ID列表
        /// </summary>
        public List<long> ShopIDs { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long? DevID { get; set; }

        /// <summary>
        /// 平台ID
        /// </summary>
        public string TPSTID { get; set; }

        /// <summary>
        /// 第三方类型  1:开发者 （DevID必传）  2：平台（TPSTID必传）
        /// </summary>
        public int ThirdType { get; set; }
    }
}
