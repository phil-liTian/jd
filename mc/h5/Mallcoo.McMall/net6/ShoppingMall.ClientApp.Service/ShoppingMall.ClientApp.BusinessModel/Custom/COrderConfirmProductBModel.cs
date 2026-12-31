using ShoppingMall.Entity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 定制订单商品确认信息
    /// </summary>
    public class COrderConfirmProductBModel
    {
        /// <summary>
        /// 商品项目
        /// </summary>
        public Product Product { get; set; }

        /// <summary>
        /// 商品Sku
        /// </summary>
        public Tuple<ProductSpec, ProductSpecExpenses> ProductSpec { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 运费实体列表
        /// </summary>
        public List<OrderConfirmDeliverBModel> DeliverBModelList { get; set; }

        /// <summary>
        /// 图片Url
        /// </summary>
        public string ImgUrl { get; set; }


        /// <summary>
        /// 商品SKu名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        /// <summary>
        /// 选择属性1 名称
        /// </summary>
        public string Property1Name { get; set; }

        /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public string Property2Name { get; set; }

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
        /// 定制文字寄语文案字体大小
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        /// 定制文字 主题合成图片
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        public string ContentImg { get; set; }



        /// <summary>
        /// 商品活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TitleTemplateID { get; set; }

        /// <summary>
        /// 寄语横向位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public COrderConfirmProductBModel()
        {
            DeliverBModelList = new List<OrderConfirmDeliverBModel>();
        }
    }
}
