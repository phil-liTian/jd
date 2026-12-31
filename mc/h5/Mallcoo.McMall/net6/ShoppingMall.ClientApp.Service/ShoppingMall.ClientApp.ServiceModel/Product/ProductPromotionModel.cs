using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Product
{
    /// <summary>
    /// 商品优惠信息
    /// </summary>
    public class ProductPromotionModel
    {
        public ProductPromotionModel()
        {
            PromotionTypeList = new List<PromotionInfo>();
        }


        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }


    }
}
