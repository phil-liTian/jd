using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
   public  class CustomPromotionResult
    {
        /// <summary>
        /// 优惠内容
        /// </summary>
        public List<PromotionResponse> Promotions { get; set; }

        /// <summary>
        /// 提示
        /// </summary>
        public string Tips { get; set; }

        public PromotionResult()
        {
            Promotions = new List<PromotionResponse>();
        }
    }
}
