using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 更新酒窖单配置信息
    /// </summary>
    public class UpdCellarCustomizeRequest : RequestModel
    {
        /// <summary>
        /// 酒窖单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品skuid
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 选择酒标ID
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 选择酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }

        /// <summary>
        /// 选择寄语ID  
        /// </summary>
        public long WineWishID { get; set; }

        /// <summary>
        /// 寄语标题
        /// </summary>
        public string WishTitle { get; set; }
        
        /// <summary>
        /// 寄语标题字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 寄语字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 寄语内容 字体大小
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
        public long TitleConfigID { get; set; }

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
