using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 新商品搜索接口出参
    /// </summary>
    public class ProductSearchDTO
    {

        public List<ProductSearchM> Products { get; set; }


        public List<ShopSearchM> Shops { get; set; }

        public ProductSearchDTO()
        {
            Products = new List<ProductSearchM>();
            Shops = new List<ShopSearchM>();
        }
    }

    public class ShopSearchM
    {
        /// <summary>
        /// 商铺ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商铺名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商铺Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商铺所在楼层
        /// </summary>
        public string FloorName { get; set; }

        /// <summary>
        /// 商铺号
        /// </summary>
        public string DoorNo { get; set; }

        /// <summary>
        /// 商铺在售数量
        /// </summary>
        public int ProductCount { get; set; }

        /// <summary>
        /// 是否含有优惠
        /// </summary>
        public bool HaveDiscount { get; set; }

        public List<ProductSearchM> Products { get; set; }

        public ShopSearchM()
        {
            Products = new List<ProductSearchM>();
        }
    }

    public class ProductSearchM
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
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// 商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal? Bonus { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 商品默认图片
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 库存数（ProductSpec.StoreCount 总和）
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 商场会员卡权限
        /// </summary>
        public string MallCardLevels { get; set; }

        /// <summary>
        /// 付费会员权限
        /// </summary>
        public string VIPCardLevels { get; set; }

        /// <summary>
        /// 商品起售数量
        /// </summary>
        public long StartNum { get; set; }

        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }

        public ProductSearchM()
        {
            PromotionTypeList = new List<PromotionInfo>();
        }
    }
}
