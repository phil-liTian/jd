using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.YTG.Response
{
    /// <summary>
    /// 获取
    /// </summary>
    public class YtgGetShopProductModel
    {

        /// <summary>
        /// 商户信息
        /// </summary>
        public YtgGetShopListModel ShopInfo { get; set; }

        /// <summary>
        /// 商品相关
        /// </summary>
        public List<YtgGetProductListModel> ProductList { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YtgGetShopProductModel()
        {
            ShopInfo=new YtgGetShopListModel();
            ProductList = new List<YtgGetProductListModel>();
        }
    }
}
