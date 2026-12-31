using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    public class GetExpandForListModel
    {
        /// <summary>
        /// 含有标签的商品集合
        /// </summary>
        public List<LabelProduct> ProductLabelList { get; set; }

        /// <summary>
        /// 含有预售提醒的商品集合
        /// </summary>
        public List<PreSaleProduct> ProductPreSaleList { get; set; }

        /// <summary>
        /// 商品参与的活动价格
        /// </summary>
        public List<ActivityPriceDto> ProductPriceList { get; set; }
        public List<ProductStoreDto> ProductStoreList { get; set; }


        public GetExpandForListModel()
        {
            ProductLabelList = new List<LabelProduct>();
            ProductPreSaleList = new List<PreSaleProduct>();
            ProductPriceList = new List<ActivityPriceDto>();
            ProductStoreList = new List<ProductStoreDto>();
        }
    }


    /// <summary>
    /// 含有标签的商品集合
    /// </summary>
    public class LabelProduct
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 标签图标路径
        /// </summary>
        public string LabelUrl { get; set; }
    }

    /// <summary>
    /// 预售商品集合
    /// </summary>
    public class PreSaleProduct
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }
    }

    /// <summary>
    /// 商品活动价格
    /// </summary>
    public class ActivityPriceDto
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }


        public ProductPriceDto ActivityPrice { get; set; }


        public List<PromotionInfo> PromotionTypeList { get; set; }

        public ActivityPriceDto()
        {
            PromotionTypeList = new List<PromotionInfo>();
        }
    }

    public class ProductPriceDto
    {
        /// <summary>
        /// 商品 属性值Ids
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        public decimal MarketPrice { get; set; }


        /// <summary>
        /// 活动价格
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 活动需支付价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 活动需支付积分
        /// </summary>
        public decimal Points { get; set; }
    }

    /// <summary>
    /// 计算商品是否含有库存
    /// </summary>
    public class ProductStoreDto
    {

        public long ProductId { get; set; }

        /// <summary>
        /// 是否含有库存
        /// </summary>
        public bool HaveStore { get; set; }
    }
}
