using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 保存 url 参数
    /// </summary>
    public class SaveArgumentsRequest
    {
        /// <summary>
        /// 保存key值
        /// </summary>
        public string UniqueCode { get; set; }


        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 酒体ID
        /// </summary>
        public long Property1ValueID { get; set; }

        /// <summary>
        /// 风味ID
        /// </summary>
        public long Property2ValueID { get; set; }

        /// <summary>
        /// 酒标ID
        /// </summary>
        public long WineLabelId { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackId { get; set; }

        /// <summary>
        /// 私定人姓名 
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 私定人姓名 字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 寄语内容 字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 寄语内容 字体大小
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        /// 私定人姓名 合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容合成图
        /// </summary>
        public string ContentImg { get; set; }

        /// <summary>
        /// 酒体说明
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TitleTemplateID { get; set; }

        /// <summary>
        /// 是否是自用提货
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 寄语横向位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }

        /// <summary>
        /// 是否手动调整过寄语
        /// </summary>
        public bool IsWordHand { get; set; }
    }
}
