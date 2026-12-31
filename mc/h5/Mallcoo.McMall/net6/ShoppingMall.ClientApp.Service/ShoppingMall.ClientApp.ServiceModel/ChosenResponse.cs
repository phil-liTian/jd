using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 首页 精选商品
    /// </summary>
    public class ChosenList
    {
        /// <summary>
        /// 首页-精选的商品分类
        /// </summary>
        public List<CustomerCategoryChosenItemSModel> ChosenCategoryList { get; set; }

        /// <summary>
        /// 首页-精选商品
        /// </summary>
        public List<ChosenSModel> ProductCategoryList { get; set; }

        /// <summary>
        /// 首页- 聚合分类
        /// </summary>
        public List<ProductChosenSModel> ProductList { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

    #region 精选商品 ChosenSModel
    /// <summary>
    /// 精选商品
    /// </summary>
    public class ChosenSModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分类列表
        /// </summary>
        public List<CustomerCategoryChosenItemSModel> ChosenCategoryItemList { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 展现方式（1：矩阵；2：图文；3：大图）
        /// </summary>
        public DisplayType DisplayType { get; set; }

        /// <summary>
        /// 首页展示条数
        /// </summary>
        public int DisplayOnIndexCount { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }
        
        /// <summary>
        /// 装饰图
        /// </summary>
        public string Photo_Decorate { get; set; }

        /// <summary>
        /// 精选商品
        /// </summary>
        public List<ProductChosenSModel> ProductChosenList { get; set; }
    }
    #endregion

    #region 首页-分类精选 CustomerCategoryChosenItemSModel
    public class CustomerCategoryChosenItemSModel
    {
        /// <summary>
        ///分类ID（Refer to collection Category）
        /// </summary>
        public long CustomerCategoryID { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string SubName { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否支持跳转其他链接（true：支持）
        /// </summary>
        public bool IsSupportJumpOtherUrl { get; set; }
        
        /// <summary>
        /// 推荐位 打开内容Url
        /// </summary>
        public string SysfunctionResUrl { get; set; }
    }
    #endregion

    #region 精选商品
    /// <summary>
    /// 精选商品
    /// </summary>
    public class ProductChosenSModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分类ID(Refer to Collection CategoryChosen)
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 商品ID（Refer to Collection Item）
        /// </summary>
        public long ItemID { get; set; }

        /// <summary>
        /// 商品：商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 品牌：英文名
        /// </summary>
        public string EName { get; set; }

        /// <summary>
        /// 中文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 类型标题
        /// </summary>
        public string ModelTitle { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Point { get; set; }

        /// <summary>
        /// 内容类型（1：商品；2：品牌）
        /// </summary>
        public ContentType ContentType { get; set; }

        /// <summary>
        /// 精选 - 商品 -类型（1：商品；2：广告位展示）
        /// </summary>
        public ItemType Type { get; set; }

        /// <summary>
        /// 推荐位 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 推荐位 打开内容Url
        /// </summary>
        public string SysfunctionResUrl { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public string PhotoDefault { get; set; }

        /// <summary>
        /// 销售数（ProductSpec.SaleCount 总和）
        /// </summary>
        public long SaleCount { get; set; }
        
        /// <summary>
        /// 排序值
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }
        
        /// <summary>
        /// 商品的优惠 种类
        /// </summary>
        public List<PromotionInfo> PromotionTypeList { get; set; }

        /// <summary>
        /// 当前库存数量
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 商品上下状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }
    }
    #endregion

    #region 精选商品 加分类名
    public class ChosenModel {

        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 装饰图
        /// </summary>
        public string DecoratePhoto { get; set; }

        /// <summary>
        /// 首页- 聚合分类
        /// </summary>
        public List<ProductChosenSModel> ProductList { get; set; }
    }
    #endregion
}
