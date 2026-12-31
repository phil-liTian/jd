using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制单 订单确认接口
    /// </summary>
    public class COrderConfirmRequest : RequestModel
    {
        /// <summary>
        ///购物车Id集合 走购物车时有效
        /// </summary>
        public List<long> ShoppingCartIds { get; set; }

        public long ProductId { get; set; }


        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID{ get; set; }

        private string _PropertyValueIds;

        /// <summary>
        /// 属性值ID
        /// </summary>
        public string PropertyValueIds
        {
            get  {
                if (this.Property1ValueID==0 && this.Property2ValueID==0) {
                    return this._PropertyValueIds;
                }
                return $"{Property1ValueID},{Property2ValueID}";
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)&& value.Contains(","))
                {
                    Property1ValueID = long.Parse(value.Split(',')[0]);
                    Property2ValueID = long.Parse(value.Split(',')[1]);
                }
                _PropertyValueIds = value;
            }
        }


        public int Quantity { get; set; }

        public int? AddrId { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelId { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackId { get; set; }


        /// <summary>
        /// 寄语配置Id
        /// </summary>
        public long WineWishId { get; set; }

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
        /// 寄语字体大小 默认小  
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        ///定制单ID 订单详情 再来一单 
        /// </summary>
        public long? COrderID { get; set; }

        /// <summary>
        /// 分销码
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 经销商自购
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TitleTemplateID { get; set; }

        /// <summary>
        /// 定制文字 主题合成图片
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        public string ContentImg { get; set; }

        /// <summary>
        /// 寄语横向位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }


        /// <summary>
        /// 分销侧，代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }
    }
}
