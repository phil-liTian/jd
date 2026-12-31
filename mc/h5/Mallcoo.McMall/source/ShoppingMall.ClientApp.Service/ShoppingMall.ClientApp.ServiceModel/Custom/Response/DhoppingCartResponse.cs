using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 定制购物车
    /// </summary>
    public class DShoppingCartResponse
    {
        /// <summary>
        /// 购物车列表
        /// </summary>
        public List<DShoppingCartSModel> ShoppingCartList { get; set; }

        /// <summary>
        /// 是否已享会员优惠
        /// </summary>
        public bool HasCardLevelPromotion { get; set; }

        public DShoppingCartResponse() {
        }
    }

    #region 购物车 DShoppingCartSModel
    public class DShoppingCartSModel 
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
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WineLabelName { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackID { get; set; }


        /// <summary>
        /// 寄语配置Id
        /// </summary>
        public long WineWishID { get; set; }

        /// <summary>
        /// 定制文字标题
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 定制文字标题 字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 定制文字 寄语文案
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 关联定制商品活动Id
        /// </summary>
        public long ActID { get; set; }


        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        /// <summary>
        /// 属性1名称
        /// </summary>
        public string PropertyValueName { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }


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
        /// 商品折扣后的售价（仅计算会员折扣部分）
        /// </summary>
        public decimal Price2 { get; set; }

        /// <summary>
        /// 商品售价优惠金额【Price - Price2】
        /// </summary>
        public decimal DiscountPrice { get; set; }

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


        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        ///  商品的优惠 种类 
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }


        /// <summary>
        /// 商品活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 主题模板配置ID（CustomTitleTemplate表ID）
        /// </summary>
        public long TitleTemplateID { get; set; }
    }
    #endregion
}
