using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model
{
    public class ShopSuggestModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// CRM 商家ID
        /// </summary>
        public string CrmShopID { get; set; }

    }
}
