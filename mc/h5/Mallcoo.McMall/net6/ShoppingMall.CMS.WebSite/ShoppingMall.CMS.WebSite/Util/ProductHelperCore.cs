using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Core
{
    public class ProductHelperCore
    {
        /// <summary>
        /// 获取该商品的默认sku的售价的中文描述
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="specDescList">该商品拥有的所有sku</param>
        /// <param name="specExpenList">该商品拥有的所有sku的所有价格</param>
        /// <returns></returns>
        public static string GetPriceDesc(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList,bool showSumPrice=false)
        {
            string priceDesc = string.Empty;
            var specExten = GetDefault(product, specDescList, specExpenList);
            if (specExten == null) { return priceDesc; }
            if (showSumPrice)
            {
                priceDesc = ProductHelper.GetPriceDesc(specExten.SumPrice, 0);
            }
            else { 
              priceDesc = ProductHelper.GetPriceDesc(specExten.Price, specExten.Points);
            }
            return priceDesc;
        }

        /// <summary>
        /// 获取默认规格的售价
        /// </summary>
        /// <param name="specDescList">规格集合</param>
        /// <param name="specExpenList">规格对应的价格集合</param>
        /// <returns></returns>
        public static ProductSpecExpenses GetDefault(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            if (product == null || specDescList == null || specDescList.Count == 0 || specExpenList == null || specExpenList.Count == 0)
            {
                return null;
            }
            var specDefault = specDescList.FirstOrDefault(x => x.IsDefault);
            if (specDefault == null)
            {
                specDefault = specDescList[0];
            }
            var specExten = specExpenList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);

            return specExten;
        }

        /// <summary>
        /// 获取该商品的默认sku的成本价
        /// </summary>
        /// <param name="product"></param>
        /// <param name="specDescList"></param>
        /// <param name="specExpenList"></param>
        /// <returns></returns>
        public static string GetCostPriceDesc(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            string costPriceDesc = "--";
            var specExten = GetDefault(product, specDescList, specExpenList);
            if (specExten == null) { return costPriceDesc; }

            costPriceDesc = specExten.CostPrice.ToString();
            return costPriceDesc;
        }
    }
}
