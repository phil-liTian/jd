
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 私人酒窖
    /// </summary>
    public class WineCellarSModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 酒窖编号
        /// </summary>
        public string CellarNo { get; set; }

        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 寄存配置唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 截至续期时间
        /// </summary>
        public DateTime? LastPayTime { get; set; }

        /// <summary>
        /// 开始回收时间
        /// </summary>
        public DateTime? RecycleTime { get; set; }

        /// <summary>
        /// 预期开始收费时间
        /// </summary>
        public DateTime? StartChargeTime { get; set; }



        /// <summary>
        /// 数量(剩余实际数量)
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        public CellarStatus CellarStatus { get; set; }

        /// <summary>
        /// 酒窖状态描述，这个状态需要根据寄存、寄送、转赠来综合判断
        /// </summary>
        public string CellarStatusDesc { get; set; }

        /// <summary>
        /// 是否是转赠，如果是，则不再支持继续转赠
        /// </summary>
        public bool IsGift { get; set; }

        #region 转库未支付相关
        /// <summary>
        /// 是否转库未支付
        /// </summary>
        public bool ChangeUnPay { get; set; }

        /// <summary>
        /// 转库时间 
        /// ChangeUnPay 为true才有值
        /// </summary>
        public DateTime? ChangeTime { get; set; }

        /// <summary>
        /// 转库单单号 
        /// ChangeUnPay 为true才有值
        /// </summary>
        public string ReOrderNo { get; set; }

        /// <summary>
        /// 支付ID
        /// ChangeUnPay 为true才有值
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 是否隐藏寄存时间
        /// </summary>
        public bool HideTime { get; set; }
        #endregion




        #region 冗余字段

        /// <summary>
        /// 寄送数量
        /// </summary>
        public int DeliveryNum;

        /// <summary>
        /// 转赠数量
        /// </summary>
        public int GiftNum;

        /// <summary>
        /// 已转赠数量
        /// </summary>
        public int GiftedNum;

        /// <summary>
        /// 转赠中数量
        /// </summary>
        public int GiftingNum;

        /// <summary>
        /// 转库数量
        /// </summary>
        public int TransferNum;

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 属性值1名称，用于酒体
        /// </summary>
        public string PropertyValueName1 { get; set; }

        /// <summary>
        /// 属性值1 对应ID
        /// </summary>
        public long Property1ValueID { get; set; }


        /// <summary>
        /// 属性值2名称，用户风味
        /// </summary>
        public string PropertyValueName2 { get; set; }

        /// <summary>
        ///  属性值2 对应ID
        /// </summary>
        public long Property2ValueID { get; set; }

        /// <summary>
        /// 商品SKU
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 酒标 OrderCustomizeDetail.Type= 酒标 =>Property1 
        /// </summary>
        public string WineLabel { get; set; }


        /// <summary>
        /// 寄语主标题
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语副标题
        /// </summary>
        public string WishSubTitle { get; set; }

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
        /// 酒标图片
        /// </summary>
        public string WineLabelImg { get; set; }

        /// <summary>
        /// 酒标背景图片
        /// </summary>
        public string WineLabelBackImg { get; set; }

        /// <summary>
        /// 酒体图片
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 风味图片
        /// </summary>
        public string RelishImg { get; set; }

        /// <summary>
        /// 定制文字标题 字体
        /// </summary>
        public string WTFont { get; set; }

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
        /// 存储方式 
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 图片  
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 单价 (TotalPrice-ServiceFee)/Quantity
        /// </summary>
        public double SalePrice { get; set; }


        /// <summary>
        /// 服务费单价 
        /// </summary>
        public decimal ServiceFee { get; set; }

        /// <summary>
        /// 单价积分 TotalPoints/Quantity
        /// </summary>
        public double SalePoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 是否可以续费
        /// </summary>
        public bool CanCharge { get; set; }

        /// <summary>
        /// 是否可以转赠
        /// </summary>
        public bool CanGift { get; set; }

        /// <summary>
        /// 是否可以寄送
        /// </summary>
        public bool CanDelivery { get; set; }

        /// <summary>
        /// 是否可以转库
        /// </summary>
        public bool CanChangeCellar { get; set; }



        /// <summary>
        /// 是否可以修改定制信息
        /// </summary>
        public bool CanUpdCustomize { get; set; }

        /// <summary>
        /// 是否已回收，当RecycleTime<当前时间， 已回收后不再支持任何操作
        /// </summary>
        public bool IsRecycled { get; set; }




        #endregion

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }


        /// <summary>
        /// 指导价
        /// </summary>
        public decimal GuidePrice { get; set; }

        /// <summary>
        /// 是否展示 指导价  true 展示
        /// </summary>
        public bool ShowGuidePrice { get; set; }


        /// <summary>
        /// 订单类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 私定人名称 预览图
        /// </summary>
        public string WineTitlePreImg { get; set; }


        /// <summary>
        /// 寄语内容 预览图
        /// </summary>
        public string WinesContentPreImg { get; set; }


        /// <summary>
        /// 免费时长转库时 是否提示"转库后，原先储存方式的剩余免费时长将不再继承"
        /// </summary>
        public bool FreeTips { get; set; }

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

        /// <summary>
        /// 瓶型
        /// </summary>
        public string BottleType { get;set; }
    }
}
