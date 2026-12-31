using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response
{

    /// <summary>
    /// 获取商户 第三方 外部id
    /// </summary>
    public class GetThirdCodeByShopIDModel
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
