using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 购物车
    /// </summary>
    public class ShoppingCartResponse
    {
        /// <summary>
        /// 购物车列表
        /// </summary>
        public List<ShoppingCartSModel> ShoppingCartList { get; set; }

        /// <summary>
        /// 是否检查积分是否足够
        /// </summary>
        public bool CheckBonus { get; set; }

        public ShoppingCartResponse() {
            this.CheckBonus = true;
        }
    }

    #region 购物车 ShoppingCartSModel
    public class ShoppingCartSModel : ICurSeckill
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品sku编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 是否 限制购买数量
        /// </summary>
        public bool HasQtyLimit { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int QtyLimit { get; set; }

        /// <summary>
        /// 计费方式
        /// </summary>
        public ExpensesType? ExpensesType { get; set; }
        
        /// <summary>
        /// 商品图片（一张）
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 规格剩余库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 商户名
        /// </summary>
        public string ShopName { get; set; }

        #region 秒杀
        /// <summary>
        /// 是否正在秒杀
        /// </summary>
        public bool IsInSeckill { get; set; }
        /// <summary>
        /// 当前秒杀id
        /// </summary>
        public long SeckillID { get; set; }
        /// <summary>
        /// 当前秒杀开始时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillBeginTime { get; set; }
        /// <summary>
        /// 当前秒杀结束时间（IsInSeckill=true有效）
        /// </summary>
        public DateTime SeckillEndTime { get; set; }
        /// <summary>
        /// 优惠金额，即节省掉的金额 = MarketPrice - SeckillPrice
        /// </summary>
        public decimal DiscountPrice { get; set; }

        #endregion

        /// <summary>
        /// 上架状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }
        /// <summary>
        ///  商品的优惠 种类 
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }

        /// <summary>
        /// 0 不打烊 不暂不营业 1 打烊 2 暂不营业
        /// </summary>
        public int CloseType { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }
    }
    #endregion
}
