using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 商品帮助类
    /// </summary>
    public class ProductHelper
    {
        /// <summary>
        /// 获取该商品的默认sku的售价的中文描述
        /// </summary>
        /// <param name="product">商品实体</param>
        /// <param name="specDescList">该商品拥有的所有sku</param>
        /// <param name="specExpenList">该商品拥有的所有sku的所有价格</param>
        /// <returns></returns>
        public static string GetPriceDesc(Product product, List<ProductSaleDesc> specDescList, List<ProductSpecExpenses> specExpenList)
        {
            string priceDesc = string.Empty;
            var specExten = GetDefault(product, specDescList, specExpenList);
            if (specExten == null) { return priceDesc; }
            priceDesc = GetPriceDesc(specExten.Price, specExten.Points);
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
        /// 获取对应的 价格中文描述
        /// </summary>
        /// <param name="price">金额</param>
        /// <param name="points">积分</param>
        /// <param name="et">计费方式</param>
        /// <returns></returns>
        public static String GetPriceDesc(decimal price, decimal points, ExpensesType et)
        {
            decimal _price = 0;
            decimal _points = 0;
            int etInt = (int)et;
            if ((etInt & 1) == 1 || (etInt == 4))
            {
                _price = price;
            }
            if ((etInt & 2) == 2 || (etInt == 4))
            {
                _points = points;
            }
            return GetPriceDesc(_price, _points);
        }

        /// <summary>
        /// 获取对应的 价格中文描述
        /// </summary>
        /// <param name="price">金额</param>
        /// <param name="points">积分</param>
        /// <returns></returns>
        public static String GetPriceDesc(decimal price, decimal points)
        {
            price = Math.Round(price, 2);
            points = Math.Ceiling(points);
            string priceDesc = string.Empty;
            if (price > 0)
            {
                priceDesc += string.Format("{0}元", price);
            }
            if (price > 0 && points > 0)
            {
                priceDesc += "+";
            }
            if (points > 0)
            {
                priceDesc += string.Format("{0}积分", points);
            }
            if (string.IsNullOrEmpty(priceDesc))
            {
                priceDesc = "0";
            }
            return priceDesc;
        }
    }
}