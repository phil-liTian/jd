using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Product
{
    /// <summary>
    /// 商品列表回参
    /// </summary>
    public class GetProductListResponse
    {
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<GetProductListSModel> ProducList { get; set; }

        public int page = 0;
    }
    public class GetProductListSModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        #region 商户相关信息
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        #endregion

        /// <summary>
        /// 商品封面图片
        /// </summary>
        public string PhotoDefault { get; set; }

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
        public decimal? Bonus { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 销售数（ProductSpec.SaleCount 总和）
        /// </summary>
        public long SaleCount { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public ExpensesType ExpensesType { get; set; }

        /// <summary>
        /// 商品折扣信息
        /// </summary>
        public ProductDiscountRateModel ProductDiscountRateModel { get; set; }

        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }

        #region 拼团相关
        /// <summary>
        /// 当前用户参团状态，一般指受邀请进来的用户参团状态判断
        /// </summary>
        public JoinType CurrentJoinType { get; set; }

        /// <summary>
        /// 交易单ID， 用于已参团后直接调整到订单详情页面使用
        /// </summary>
        public long OrderTradeID { get; set; }

        #endregion
    }
}
