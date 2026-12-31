using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
   public  class UpdShoppingCartRequest : RequestModel
    {
        public long ID { get; set; }

      
        public long ProductId { get; set; }
        public string PropertyValueIds { get; set; }
        public long WineLabelID { get; set; }
        public long WineLabelBackID { get; set; }
        public long WineWishID { get; set; }
        public string WishTitle { get; set; }
        public string WTFont { get; set; }
        public string WishContent { get; set; }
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

        /// <summary>
        /// 是否手动调整
        /// </summary>
        public bool IsWordHand { get; set; }
    }
}
