using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model
{
    public class ShopFieldReturnModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// 商家编号
        /// </summary>
        public string CrmShopID { get; set; }
    }
}
