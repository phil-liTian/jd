using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response
{
    public class GetThirdCodeByShopIDsModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///  外部id
        /// </summary>
        public string ShopCode { get; set; }
    }
}
