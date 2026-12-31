using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 根据商户Id集合获取商户信息（仅入驻商户）
    /// </summary>
    public class GetShopByIdsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID集合 若为空，则获取商场全部入驻商户
        /// </summary>
        public List<long> ShopIDList { get; set; }
    }
}
