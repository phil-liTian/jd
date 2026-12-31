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
    public class GetShopInfoParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填项】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 开发者ID【必填项】
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 该商户在猫酷系统中的唯一编号(与 crmShopID、devShopID 三选一)
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// 该商户在商场CRM系统中的唯一编号 shopCode(与 shopID、devShopID 三选一)
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统(与 shopID、crmShopID 三选一)
        /// </summary>
        public string DevShopID { get; set; }
    }
}
