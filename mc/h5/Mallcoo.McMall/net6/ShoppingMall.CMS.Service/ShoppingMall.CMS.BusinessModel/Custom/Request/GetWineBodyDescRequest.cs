using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取酒体说明
    /// </summary>
    public class GetWineBodyDescRequest
    {

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// skuId
        /// </summary>
        public string SkuID { get; set; }
    }
}
