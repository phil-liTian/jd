using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 酉无忌获取商品详情接口出参
    /// </summary>
    public class YODGetProductDetailVO
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 酒体信息集合
        /// </summary>
        public List<WineBodySModel> WineBodyList { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }
    }

    public class WineBodySModel
    {
        /// <summary>
        /// 商品属性值Id  product_property_value表ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 商品属性值名称 product_property_value表name
        /// </summary>
        public string PropertyValueName { get; set; }

        /// <summary>
        /// 年份
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 单酒体简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 示意图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 售价(未优惠前)
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
    }
}
