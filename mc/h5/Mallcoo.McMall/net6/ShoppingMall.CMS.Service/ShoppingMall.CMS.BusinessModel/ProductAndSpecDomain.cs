using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取商品信息及规格、价格
    /// </summary>
    public class ProductAndSpecDomain
    {
        public List<Product> Products { get; set; }

        public int ProductCount { get; set; }

        public List<Photo> PhotoUrls { get; set; }

        public List<ProductSaleDesc> ProductSaleDescs { get; set; }

        public List<ProductSpec> ProductSpecs { get; set; }

        public List<ProductSpecExpenses> ProductSpecExpenses { get; set; }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        public List<ShopInfoModel> Shops { get; set; }

        /// <summary>
        /// 被禁用的商户Id集合 （mp中会用到）
        /// </summary>
        public List<long> ForbiddenShopIds { get; set; }

        public ProductAndSpecDomain()
        {
            this.ProductCount = 0;
            this.ProductSaleDescs = new List<ProductSaleDesc>();
            this.Products = new List<Product>();
            this.PhotoUrls = new List<Photo>();
            this.Shops = new List<ShopInfoModel>();
            this.ProductSpecs = new List<ProductSpec>();
            this.ProductSpecExpenses = new List<ProductSpecExpenses>();
        }
    }

    /// <summary>
    /// 获取商品信息及规格、价格
    /// </summary>
    public class GetProductAndSpecRequest
    {
        public string Keyword { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public List<long> ProductIDs { get; set; }


        public string jsFunc { get; set; }

        /// <summary>
        /// 是否初始显示
        /// </summary>
        public bool IsInit { get; set; }

        /// <summary>
        /// 是否过滤禁用商户 默认禁用
        /// </summary>
        public bool IsFilterBannedShop { get; set; }

        public GetProductAndSpecRequest()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
            this.IsFilterBannedShop = true;
        }
    }

}
