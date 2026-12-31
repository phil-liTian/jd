using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class PromotionPriceResponse
    {
    }

    public class PromotionPriceRequest {
        /// <summary>
        /// 选择的券VCode
        /// </summary>
        public string CouponStr { get; set; }

        /// <summary>
        /// 商品列表JSON字符串 包含信息skuid, shoppid,quantity,saleprice  
        /// </summary>
        public string ProductStr { get; set; }
    }
}
