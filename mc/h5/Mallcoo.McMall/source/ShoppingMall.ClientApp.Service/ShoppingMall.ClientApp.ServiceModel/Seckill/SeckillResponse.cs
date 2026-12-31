using ShoppingMall.Enum;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 秒杀活动
    /// </summary>
    public class SeckillModel
    {
        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 秒杀活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 活动日期
        /// </summary>
        public DateTime ActivityDate { get; set; }

        /// <summary>
        /// 活动时段
        /// </summary>
        public SeckillPeriod Period { get; set; }

        /// <summary>
        /// 秒杀活动的商品总数
        /// </summary>
        public long ItemCount { get; set; }

        /// <summary>
        /// 商品列表
        /// </summary>
        public List<SeckillItemSModel> Products { get; set; }
    }

    public class SeckillSettingModel
    {
        /// <summary>
        /// 是否显示首页秒杀
        /// </summary>
        public bool IsDisplayIndex { get; set; }
    }

    /// <summary>
    /// 商品
    /// </summary>
    public class SeckillItemSModel
    {
        /// <summary>
        /// 秒杀id
        /// </summary>
        public long SeckillID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品封面图片
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170 (规格名称)
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        ///  秒杀价(老板)
        /// </summary>
        public decimal SeckillPrice { get; set; }

        /// <summary>
        ///  秒杀价-需支付金额
        /// </summary>
        public decimal SKPrice { get; set; }

        /// <summary>
        ///  秒杀价-需支付积分
        /// </summary>
        public decimal SKPoints { get; set; }

        /// <summary>
        /// 市场价 (在秒杀中用的是sku销售价SumPrice)
        /// </summary>
        public decimal MarketPrice { get; set; }


        /// <summary>
        /// 优惠金额，即节省掉的金额，DiscountPrice = MarketPrice - SeckillPrice
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 是否已售完
        /// </summary>
        public bool IsSaleOut { get; set; }

        /// <summary>
        /// 0 售完 1 未售完
        /// </summary>
        public int SaleOutRank { get; set; }

        /// <summary>
        /// 活动排序
        /// </summary>
        public long ARank { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 秒杀开始时间
        /// </summary>
        public DateTime SeckillBeginTime { get; set; }

        /// <summary>
        /// 秒杀结束时间
        /// </summary>
        public DateTime SeckillEndTime { get; set; }

        /// <summary>
        /// 活动子集Id
        /// </summary>
        public long SeckillItemId { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutInId { get; set; }

        /// <summary>
        /// 类型 1 商场 2 商户
        /// </summary>
        public SeckillClassify Classify { get; set; }
    }


    public class SeckillPricesSModel
    {
        /// <summary>
        /// 秒杀id
        /// </summary>
        public long SeckillID { get; set; }
        /// <summary>
        /// 秒杀开始时间
        /// </summary>
        public DateTime SeckillBeginTime { get; set; }

        /// <summary>
        /// 秒杀结束时间
        /// </summary>
        public DateTime SeckillEndTime { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        public long SpecID { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        ///  秒杀价
        /// </summary>
        public decimal SeckillPrice { get; set; }

        /// <summary>
        /// 秒杀需支付金额
        /// </summary>
        public decimal SKPrice { get; set; }
        /// <summary>
        /// 秒杀需支付积分
        /// </summary>
        public decimal SKPoints { get; set; }

        /// <summary>
        /// 秒杀库存
        /// </summary>
        public long SeckillStock { get; set; }
    }
}
