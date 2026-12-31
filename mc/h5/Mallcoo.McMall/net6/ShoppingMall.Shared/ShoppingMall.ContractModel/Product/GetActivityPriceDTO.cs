using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Product
{
    /// <summary>
    /// 获取商品 活动价格接口出参
    /// </summary>
    public class GetActivityPriceDTO
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品活动价格集合
        /// </summary>
        public List<ProductPriceDTO> PriceList { get; set; }

        /// <summary>
        /// 商品参与营销活动类型
        /// </summary>
        public List<PromotionDTO> JoinTypeList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetActivityPriceDTO() {
            PriceList = new List<ProductPriceDTO>();
            JoinTypeList = new List<PromotionDTO>();
        }
    }

    /// <summary>
    /// 商品 属性值Ids 商品价格
    /// </summary>
    public class ProductPriceDTO
    {
        /// <summary>
        /// 活动类型
        /// </summary>
        public PromotionCatetory Type { get; set; }
        /// <summary>
        /// 商品 属性值Ids
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品原销售价
        /// </summary>
        public decimal OrlSumPrice { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 活动价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 需支付价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long RefId { get; set; }
    }

    /// <summary>
    /// 优惠种类
    /// </summary>
    public class PromotionDTO {
        /// <summary>
        /// 优惠类型
        /// </summary>
        public PromotionCatetory PromotionType { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long RefId { get; set; }
    }
}
