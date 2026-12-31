using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 享库存获取商品列表接口出参
    /// </summary>
    public class GetXKCUNProductsDto
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public ProductPrepaidType ProductPrepaidType { get; set; }

        /// <summary>
        /// 第三方来源，用于标记是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商品封面图片
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 上架状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }
    

        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }
    }
}
