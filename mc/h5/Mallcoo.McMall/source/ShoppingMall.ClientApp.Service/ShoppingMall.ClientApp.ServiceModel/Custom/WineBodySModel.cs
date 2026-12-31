
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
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
        /// 是否为默认酒体
        /// </summary>
        public bool IsDefault { get; set; }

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

        /// <summary>
        /// 是否开启会员等级折扣
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 商品折扣后的售价
        /// </summary>
        public decimal Price2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【Price - Price2】
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 当前享受会员折扣的卡级信息
        /// </summary>
        public CardLevelDRConfigModel CurrentDRCardLevel { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public bool ShowSellOut { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }


        /// <summary>
        /// sku批次号
        /// </summary>
        public string SkuBatch { get; set; }

        /// <summary>
        /// 限量库存
        /// </summary>
        public string TotalStock { get; set; }

        /// <summary>
        /// 当前库存
        /// </summary>
        public long CurrentStock { get; set; }
    }
}
