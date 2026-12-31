using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductDomain
    {
        public List<Product> Products { get; set; }

        public int ProductCount { get; set; }

        public List<Photo> PhotoUrls { get; set; }

        public List<ProductSaleDesc> ProductSaleDescs { get; set; }

        /// <summary>
        /// 默认的sku
        /// </summary>
        public List<ProductSpecExpenses> ProductSpecExpenses { get; set; }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        public List<ShopInfoModel> Shops { get; set; }

        #region 公共商品库

        /// <summary>
        /// 渠道与商品对应关系表
        /// </summary>
        public List<ProductChannelMapDomain> ProductChannelMapList { get; set; }

        /// <summary>
        /// 商品拓展信息
        /// </summary>
        public List<ProductExpand> ProductExpands { get; set; }

        #endregion

        /// <summary>
        /// 商品会员权限
        /// </summary>
        public Dictionary<long,Tuple<string,string>> ProductAuthDict { get; set; }

        /// <summary>
        /// 投放渠道信息
        /// </summary>
        public List<ProductDeliveryChannels> ProductDeliveryChannels { get; set; }  

        /// <summary>
        /// 商场名称字典
        /// </summary>
        public Dictionary<long,string> MallDict { get; set; }

        public ProductDomain()
        {
            this.ProductCount = 0;
            this.ProductSaleDescs = new List<ProductSaleDesc>();
            this.Products = new List<Product>();
            this.PhotoUrls = new List<Photo>();
            this.ProductChannelMapList=new List<ProductChannelMapDomain>();
            this.Shops = new List<ShopInfoModel>();
            this.ProductExpands = new List<ProductExpand>();
            this.MallDict = new Dictionary<long, string>();
        }
    }
}
