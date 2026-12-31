using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class UpdateVipRightsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品IDs
        /// </summary>
        public List<long> ProductIDs { get; set; }

        /// <summary>
        /// 支持的商场会员权限
        /// </summary>
        public string MallCardLevels { get; set; }

        /// <summary>
        /// 支持的付费会员权限
        /// </summary>
        public string VIPCardLevels { get; set; }
    }
}
