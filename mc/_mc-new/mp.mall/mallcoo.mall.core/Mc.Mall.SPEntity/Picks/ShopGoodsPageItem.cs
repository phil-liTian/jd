using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;


namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商品2.0
    /// </summary>
    public class ShopGoodsPageItem : BasePageItem
    {
        /// <summary>
        /// 上边距等css元素
        /// </summary>
        public List<PageBuild.Attribute> Attributes { get; set; }

        /// <summary>
        /// 是否显示标题
        /// </summary>
        public bool IsShowTitle { get; set; } = true;
        /// <summary>
        /// 标题样式【0、无；1、一个标题；2、多个标题切换】
        /// </summary>
        public int TitleStyle { get; set; } = 1;
        /// <summary>
        /// 是否打开更多
        /// </summary>
        public bool IsOpenMore { get; set; } = true;
        /// <summary>
        /// 样式选中【一行几个】
        /// </summary>
        public int StyleChoise { get; set; } = 2;
        /// <summary>
        /// 展示效果【1、平铺；2、向左滑动】
        /// </summary>
        public int ShowEffect { get; set; } = 1;
        /// <summary>
        /// 展示行数
        /// </summary>
        public int ShowLineCount { get; set; } = 2;
        /// <summary>
        /// 展示商品个数
        /// </summary>
        public int ShowGoodsCount { get; set; } = 12;
        /// <summary>
        /// 数据来源【1、团购；2、电商】
        /// </summary>
        public int ProductDataSource { get; set; } = 2;
        /// <summary>
        /// 是否展示商品名称
        /// </summary>
        public bool IsShowGoodsName { get; set; } = true;
        /// <summary>
        /// 是否展示商品价格
        /// </summary>
        public bool IsShowGoodsPrice { get; set; } = true;
        /// <summary>
        /// 商品售价颜色
        /// </summary>
        public string GoodsPriceColor { get; set; } = "rgba(239,17,17,1)";
        /// <summary>
        /// 是否展示商品划线价
        /// </summary>
        public bool IsShowScribingPrice { get; set; } = true;
        /// <summary>
        /// 是否展示优惠标签【电商】
        /// </summary>
        public bool IsShowDiscountTab { get; set; } = true;
        /// <summary>
        /// 是否展示倒计时【团购】
        /// </summary>
        public bool IsShowCountDown { get; set; } = false;
        /// <summary>
        /// 是否展示按钮【电商】
        /// </summary>
        public bool IsShowButton { get; set; } = true;
        /// <summary>
        /// 按钮图片【电商】
        /// </summary>
        public string ButtonImg { get; set; }
        /// <summary>
        /// 商品分类集合
        /// </summary>
        public List<GoodsCategory> GoodsCategoryItems { get; set; }

        /// <summary>
        /// 商品2.0
        /// </summary>
        public ShopGoodsPageItem()
        {
            PageAsse = PageAsse.Shop_Goods;
            Attributes = new List<PageBuild.Attribute>();
            GoodsCategoryItems = new List<GoodsCategory>();
        }
    }

    /// <summary>
    /// 商品分类展示
    /// </summary>
    public class GoodsCategory
    {
        /// <summary>
        /// 展示名称
        /// </summary>
        public string ShowCategoryName { get; set; }

        /// <summary>
        /// 分类类型【1、精选分类；2、精选商品；5、团购列表；6、团购分类】
        /// </summary>
        public int CategoryType { get; set; }

        /// <summary>
        /// 展示内容得分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
    }
}
