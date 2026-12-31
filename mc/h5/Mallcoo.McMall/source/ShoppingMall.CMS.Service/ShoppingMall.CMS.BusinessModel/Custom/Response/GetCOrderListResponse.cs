using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetCOrderListResponse
    {
        /// <summary>
        /// 定制单集合
        /// </summary>
        public List<COrderListModel> COrderListModels { get; set; }

        /// <summary>
        /// 商场基础配置
        /// </summary>
        public List<MallConfig> MallConfigs { get; set; }

        /// <summary>
        /// 发票相关信息
        /// </summary>
        public List<OrderInvoiceDomain> Invoices { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;

        public GetCOrderListResponse()
        {
            TotalCount = 0;
            this.COrderListModels = new List<COrderListModel>();
        }
    }

    public class COrderListModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderID { get; set; }


        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 原订单编号  （Order表）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 批量定制单单号
        /// </summary>
        public string BCOrderNo { get; set; }


        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 定制开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 定制结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 下单人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 订单类型 0、1 普通订单  2 经销商自用提货订单  
        /// </summary>
        public CustomOrderType OrderType { get; set; }


        /// <summary>
        /// 定制数量
        /// </summary>
        public int Quantity { get; set; }

        #region 冗余字段

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductNames { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string DepositNames { get; set; }

        /// <summary>
        /// 酒币扣减
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 酒币优惠
        /// </summary>
        public decimal BonusAmount { get; set; }

        /// <summary>
        /// 转赠状态描述
        /// </summary>
        public string GiftStatusDesc { get; set; }

        ///// <summary>
        ///// 寄存状态描述
        ///// </summary>
        //public string DepositStatusDesc { get; set; }

        /// <summary>
        /// 定制预计周期
        /// </summary>
        public int EstimateTime { get; set; }

        #endregion


        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        #region 导出专用


        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }


        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? PayTime { get; set; }


        /// <summary>
        /// 订单完成时间
        /// </summary>
        public DateTime? CompleteTime { get; set; }



        /// <summary>
        /// 服务费
        /// </summary>
        public decimal ServiceFee { get; set; }


        /// <summary>
        /// 服务费 优惠
        /// </summary>
        public decimal SFeePromotion { get; set; }

        /// <summary>
        /// 优惠退款（元）
        /// </summary>
        public decimal BackTotalPromotion { get; set; }

        /// <summary>
        /// 优惠退酒币
        /// </summary>
        public decimal BackBonus { get; set; }

        /// <summary>
        /// 订单退款金额（元）
        /// </summary>
        public decimal BackOrderAmount { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime LastTime { get; set; }

        /// <summary>
        /// 定制相关
        /// </summary>
        public List<CustomizeDto> Customizes { get; set; }

        /// <summary>
        /// 酒窖列表
        /// </summary>
        public List<WineCellarDto> WineCellars { get; set; }

        /// <summary>
        /// 订单SKU相关
        /// </summary>
        public List<OrderSkuDto> OrderSkus { get; set; }


        /// <summary>
        /// 经销商券优惠返点
        /// </summary>
        public decimal AgentCouponRebate { get; set; }

        /// <summary>
        /// 定制详情 列表
        /// </summary>
        public List<CustomOrderDetail> OrderDetails { get; set; }

        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionIds { get; set; }

        /// <summary>
        /// 所属渠道
        /// </summary>
        public string Channel { get; set; }

        #endregion


        /// <summary>
        /// 优惠券优惠
        /// </summary>
        public decimal CouponPromotion { get; set; }

        /// <summary>
        /// 会员折扣优惠
        /// </summary>

        public decimal MemberPromotion { get; set; }

        /// <summary>
        /// 是否是线下转账订单
        /// </summary>
        public bool IsRemitPay { get; set; }

        /// <summary>
        /// 线下打款状态
        /// </summary>
        public RemitStatusEnum RemitStatus { get; set; }

        /// <summary>
        /// 用户相关信息
        /// </summary>
        public UserDto UserInfo { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

     
    }

    public class CustomizeDto
    {
        /// <summary>
        /// 原订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>

        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string Relish { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WineLabel { get; set; }

        /// <summary>
        /// 酒标背景名称
        /// </summary>
        public string WineBackLabel { get; set; }

        /// <summary>
        /// 主标题文字
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语内容文字
        /// </summary>
        public string WishContent { get; set; }

        /// <summary>
        /// 主标题字体
        /// </summary>
        public string WishTitleFont { get; set; }

        /// <summary>
        /// 寄语内容字体
        /// </summary>
        public string WishContentFont { get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        public string ContentSize { get; set; }

        /// <summary>
        /// 商品数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品退款数量
        /// </summary>
        public int BackQuantity { get; set; }
    }

    public class CustomOrderRoot
    {
        /// <summary>
        /// 定制单
        /// </summary>
        public CustomOrder CustomOrder { get; set; }

        /// <summary>
        /// 定制单明细
        /// </summary>
        public List<CustomOrderDetail> CustomOrderDetails { get; set; }

        /// <summary>
        /// 订单制定明细
        /// </summary>
        public List<OrderCustomizeDetail> OrderCustomizeDetails { get; set; }

        /// <summary>
        /// 寄语合成图相关信息
        /// </summary>
        public List<CustomPhoto> CustomPhotos { get; set; }


        /// <summary>
        /// 酒窖单寄语合成图相关信息
        /// </summary>
        public List<CustomPhoto> CellarPhotos { get; set; }

        /// <summary>
        /// 发货信息
        /// </summary>
        public List<Express> Expresses { get; set; }

        /// <summary>
        /// 寄送记录
        /// </summary>
        public List<CellarDeliveryDetail> CellarDeliveryDetails { get; set; }

        /// <summary>
        /// 寄送定制信息
        /// </summary>
        public List<CellarCustomizeDetail> CellarCustomizeDetails { get; set; }
    }

    public class UserDto
    {
        /// <summary>
        /// 下单人uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单人类型
        /// </summary>
        public DrpUserType UType { get; set; }


        /// <summary>
        /// 上级UID
        /// </summary>
        public long PUID { get; set; }

        /// <summary>
        /// 上级用户类型
        /// </summary>
        public DrpUserType PUType { get; set; }

        /// <summary>
        /// 上级姓名
        /// </summary>
        public string PName { get; set; }

        /// <summary>
        /// 上级手机号
        /// </summary>
        public string PMobile { get; set; }


        /// <summary>
        /// 绑定上级 员工分享官类型 
        /// 若为 BindUserType=2 并且是yod excel中导入的 则为员工分享官 
        /// 若为 BindUserType=7 并且是yod excel中导入的 则为员工 
        /// </summary>
        public DrpUserType PDistrType { get; set; }

        /// <summary>
        /// 绑定分享官等级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 绑定平台用户
        /// </summary>
        public string PlatformUserName { get; set; }

        /// <summary>
        /// 绑定平台用户手机号
        /// </summary>
        public string PlatformUserMobile { get; set; }

        /// <summary>
        /// 所属上级分享官名称
        /// </summary>
        public string ParentDistributorName { get; set; }

        /// <summary>
        /// 所属上级分享官手机号
        /// </summary>
        public string ParentDistributorMobile { get; set; }
    }
}
