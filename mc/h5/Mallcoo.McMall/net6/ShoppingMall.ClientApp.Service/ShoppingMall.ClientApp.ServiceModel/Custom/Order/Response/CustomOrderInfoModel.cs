using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// 获取用户订单详情接口回参Model
    /// </summary>
    public class CustomOrderInfoModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 原订单ID
        /// </summary>
 
        public long OrderID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 订单交易流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        ///下单人ID
        /// </summary>
        public long UID { get; set; }

        #region 收货信息 

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public long ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public long CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public long DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        #endregion

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单总优惠金额
        /// </summary>
        public double PromotionPrice { get; set; }


        /// <summary>
        /// 订单总优惠金额
        /// </summary>
        public double SubPromotionPrice { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal PostFee { get; set; }

        /// <summary>
        /// 服务费-寄存总费用（我的服务-》寄存服务费 = ServiceFee - BackServiceFee）
        /// </summary>
        public double ServiceFee { get; set; }

        /// <summary>
        /// 退服务费-寄存总费用
        /// </summary>
        public double BackServiceFee { get; set; }

        /// <summary>
        /// 订单退款总金额
        /// </summary>
        public double BackTotalPrice { get; set; }

        /// <summary>
        /// 订单退款总积分
        /// </summary>
        public double BackPoints { get; set; }

        /// <summary>
        /// 退运费
        /// </summary>
        public double BackPostFee { get; set; }


        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 订单状态名称
        /// </summary>
        public string OrderStatusName { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 收货时间
        /// </summary>
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 付款时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 原订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        #region 商户信息相关

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        #endregion

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 配送方式名称
        /// </summary>
        public string TransportFormTypeName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 支付剩余时间
        /// </summary>
        public DateTime PayRemainTime { get; set; }

        /// <summary>
        /// 确认收货剩余时间
        /// </summary>
        public DateTime ReceiptRemainTime { get; set; }

        /// <summary>
        /// 服务器
        /// </summary>
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 订单明细集合
        /// </summary>
        public List<COrderDetailInfoModel> OrderDetailList { get; set; }

        #region 我的服务
        /// <summary>
        /// 配送服务状态（0：未使用，1：已完成）
        /// </summary>
        public int ExpressStatus { get; set; }

        /// <summary>
        /// 寄存服务状态（0：未使用，1：已完成）
        /// </summary>
        public int DepositStatus { get; set; }
        #endregion

        #region 可操作能力
        /// <summary>
        /// 订单可取消
        /// </summary>
        public bool CanCancel { get; set; }

        /// <summary>
        /// 订单可支付
        /// </summary>
        public bool CanPay { get; set; }

        /// <summary>
        /// 订单可再来一单
        /// </summary>
        public bool CanAgainOrder { get; set; }

        /// <summary>
        /// 订单可确认收货
        /// </summary>
        public bool CanConfirmSend { get; set; }

        /// <summary>
        /// 订单可查看酒窖通行证
        /// </summary>
        public bool CanWineCellar { get; set; }

        /// <summary>
        /// 订单可查看物流信息
        /// </summary>
        public bool CanExpress { get; set; }

        /// <summary>
        /// 是否可以评论
        /// </summary>
        public bool CanComment { get; set; }

        /// <summary>
        /// 是否已经评论
        /// </summary>
        public bool IsComment { get; set; }

        /// <summary>
        /// 是否可线下汇款
        /// </summary>
        public bool CanRemitPay { get; set; }

        /// <summary>
        /// 发票信息
        /// </summary>
        public InvoiceDto Invoice { get; set; }


        /// <summary>
        /// 是否支持线上开票
        /// </summary>
        public bool SupportInvoice { get; set; }

        /// <summary>
        /// 是否支持增值税开票
        /// </summary>
        public bool SupportVATInvoice { get; set; }

        /// <summary>
        /// 不支持开增值税发票提示
        /// </summary>
        public string VATInvoiceTips { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public InvoiceStatusEnum InvoiceStatus { get; set; }

        /// <summary>
        /// 开票单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 开票商场
        /// </summary>
        public long InvoiceMallId { get; set; }

        /// <summary>
        /// 是否可修改物流地址信息
        /// </summary>
        public bool CanUpdateReceiveAddress { get; set; }

        /// <summary>
        /// 是否可修改定制信息
        /// </summary>
        public bool CanUpdateCustomInfo { get; set; }
        #endregion

        /// <summary>
        ///商品ID 查看评论使用
        /// </summary>
        public long ProductID { get; set; }


        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }


        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量定制单No
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 是否展示定制信息
        /// </summary>
        public bool ShowCustom { get; set; }
    }

    public class COrderDetailInfoModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 原订单ID（Order表）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 原订单明细 Id
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单退款总金额
        /// </summary>
        public double BackTotalPrice { get; set; }

        /// <summary>
        /// 订单退款总积分
        /// </summary>
        public double BackTotalPoints { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品Sku编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// 属性1名称
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退款数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 商品实际售卖单价
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 服务费-寄存总费用
        /// </summary>
        public double ServiceFee { get; set; }

        /// <summary>
        /// 退服务费-寄存总费用
        /// </summary>
        public double BackServiceFee { get; set; }

        /// <summary>
        /// 明细状态
        /// </summary>
        public COrderDetailStatus COrderDetailStatus { get; set; }

        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WinesLabelName { get; set; }
        /// <summary>
        /// 寄语主题
        /// </summary>
        public string WinesTitle { get; set; }

        /// <summary>
        /// 私定人名称 预览图
        /// </summary>
        public string WineTitlePreImg { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WinesContent { get; set; }

        /// <summary>
        /// 寄语内容 预览图
        /// </summary>
        public string WinesContentPreImg { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderId { get; set; }

        #region 可支持能力
        /// <summary>
        /// 订单可申请退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 订单可申请售后
        /// </summary>
        public bool CanSaleAfter { get; set; }

        /// <summary>
        /// 是否展示查看退款或售后详情
        /// </summary>
        public bool ShowRefundBtn { get; set; }
        #endregion
    }
}
