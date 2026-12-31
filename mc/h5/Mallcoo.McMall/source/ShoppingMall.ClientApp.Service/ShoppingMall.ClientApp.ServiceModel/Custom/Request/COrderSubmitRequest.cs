using Mallcoo.Lib.Enum;
using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 定制订单 提交接口入参
    /// </summary>
    public class COrderSubmitRequest : RequestModel
    {
        /// <summary>
        ///购物车Id集合 走购物车时有效
        /// </summary>
        public List<long> ShoppingCartIds { get; set; }

        /// <summary>
        /// 用户收货地址ID
        /// </summary>
        public long? AddrId { get; set; }

        /// <summary>
        /// 商品信息集合
        /// </summary>
        public List<COrderProductSModel> ProductModelList { get; set; }

        /// <summary>
        /// 来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 订阅消息 用户授权Id
        /// </summary>
        public string MsgAuthApplyId { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string IdentityName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNo { get; set; }

        /// <summary>
        /// 优惠组件信息
        /// </summary>
        public string PromotionData { get; set; }

        /// <summary>
        /// 选择寄存方式唯一标识
        /// </summary>
        public string DepositUniqueID { get; set; }

        /// <summary>
        /// 用户发票信息Id
        /// </summary>
        public long UserInvoiceId { get; set; }


        /// <summary>
        /// 分销码
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 经销商自购
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 使用积分抵现 积分数
        /// </summary>
        public decimal UseBonus { get; set; }

        /// <summary>
        /// 分销侧，代下单单号
        /// </summary>
        public string DistributOrderNo { get; set; }

        /// <summary>
        /// 三五好友酒局活动ID
        /// </summary>
        public long WineID { get; set; }
    }

    /// <summary>
    /// 下单商品信息
    /// </summary>
    public class COrderProductSModel
    {

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        private string _PropertyValueIds;

        /// <summary>
        /// 规格值Ids | 2,3
        /// </summary>
        public string PropertyValueIds
        {
            get
            {
                if (this.Property1ValueID == 0 && this.Property2ValueID == 0)
                {
                    return this._PropertyValueIds;
                }
                return $"{Property1ValueID},{Property2ValueID}";
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && value.Contains(","))
                {
                    Property1ValueID = long.Parse(value.Split(',')[0]);
                    Property2ValueID = long.Parse(value.Split(',')[1]);
                }
                _PropertyValueIds = value;
            }
        }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 运输方式（1：快递、2：EMS、3：平邮）
        /// </summary>
        public TransportFormType? TransportFormType { get; set; }

        /// <summary>
        /// 选择属性1 属性值Id
        /// </summary>
        public long Property1ValueID { get; set; }

        // /// <summary>
        /// 选择属性2 属性值Id
        /// </summary>
        public long Property2ValueID { get; set; }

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
        /// 定制文字寄语文案字体大小 默认小 22 ， 22 小 、26 标准、 30 大 、 34 特大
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
    }

}
