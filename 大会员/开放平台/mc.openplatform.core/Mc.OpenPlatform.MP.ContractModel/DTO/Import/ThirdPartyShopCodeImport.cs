using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Import
{
    public class ThirdPartyShopCodeImport
    {
        /// <summary>
        ///商户ID
        /// </summary>
        public string ShopID { get; set; }

        /// <summary>
        /// 第三方类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyCode { get; set; }

        /// <summary>
        /// 外部ID
        /// </summary>
        public string ExternalID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 第三方名称 
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 错误原因 
        /// </summary>
        public string ErrorReason { get; set; }
    }
}
