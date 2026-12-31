using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class SeckillBModel
    {

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 当前活动距离开始或结束类型 1|距开开始还有多长时间  2|距结束还剩多长时间  3|距下次开始还有多长时间 4|已结束 
        /// </summary>
        public SeckillTimeType TimeType { get; set; }

        /// <summary>
        /// 活动开始或结束时间
        /// </summary>
        public DateTime ActivityTime { get; set; }

        /// <summary>
        /// 活动下商品数量（合并规格之后）
        /// </summary>
        public int ItemCount { get; set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long Id { get; set; }

        public List<SeckillProductInfo> Products { get; set; }

        public SeckillBModel() {
            Products = new List<SeckillProductInfo>();
        }
    }

    public class SeckillProductInfo
    {

        /// <summary>
        /// 类型 1 商场 2 商户
        /// </summary>
        public SeckillClassify Classify { get; set; }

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
        /// 优惠金额，即节省掉的金额，DiscountPrice = 销售价 - 需支付价格
        /// </summary>
        public decimal DiscountPrice { get; set; }

        /// <summary>
        /// 是否已售完
        /// </summary>
        public bool IsSaleOut { get; set; }

        /// <summary>
        /// 活动排序
        /// </summary>
        public long ARank { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
    }
}
