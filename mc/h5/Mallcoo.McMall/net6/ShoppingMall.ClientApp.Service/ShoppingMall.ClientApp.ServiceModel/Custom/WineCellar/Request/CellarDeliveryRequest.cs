using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar
{
    /// <summary>
    /// 酒窖商品寄送接口入参DTO
    /// </summary>
    public class CellarDeliveryRequest : RequestModel
    {
        /// <summary>
        /// 定制订单ID【必填】
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 酒窖ID【必填】
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 要寄送的数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 用户选择的收货地址ID
        /// </summary>
        public long AddrID { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelID { get; set; }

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
        /// 寄语主题 合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string ContentImg { get; set; }

        /// <summary>
        /// 主题配置ID（CustomTitleConfig表ID）
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板配置ID（CustomTitleTemplate表ID）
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
    }
}
