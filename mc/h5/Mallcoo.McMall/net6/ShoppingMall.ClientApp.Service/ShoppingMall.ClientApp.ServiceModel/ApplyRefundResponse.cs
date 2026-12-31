using Mc.Mall.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 退款详情用DTO
    /// </summary>
    public class ApplyRefundResponse
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 退还积分
        /// </summary>
        public decimal ReturnBonus { get; set; }

        /// <summary>
        ///  退款金额
        /// </summary>
        public decimal ReturnAmount { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付方式描述
        /// </summary>
        public string PayTypeName { get; set; }

        /// <summary>
        /// 积分抵扣
        /// </summary>
        public bool MemberPay { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime ApplyReturnTime { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 申请说明
        /// </summary>
        public string ReturnNote { get; set; }

        /// <summary>
        /// 申请审核时间
        /// </summary>
        public DateTime? CheckReturnTime { get;set;}

        /// <summary>
        /// 退款完成时间
        /// </summary>
        public DateTime? ReturnedTime { get; set; }

        /// <summary>
        /// 用户发货时间
        /// </summary>
        public DateTime? UserDeliveryTime { get; set; }

        /// <summary>
        /// 退款申请驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        #region 收货人信息

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }
        
        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        #endregion

        #region 退货地址信息

        /// <summary>
        /// 商户联系人
        /// </summary>
        public string ShopContactName { get; set; }

        /// <summary>
        /// 商户联系方式
        /// </summary>
        public string ShopContactNumber { get; set; }

        /// <summary>
        /// 商户联系地址
        /// </summary>
        public string ShopReceiveAddress { get; set; }

        #endregion

        /// <summary>
        /// 退款状态
        /// </summary>
        public ReturnOrderStatus ReturnOrderStatus { get; set; }

        /// <summary>
        /// 退款失败原因
        /// </summary>
        public string ReturnFailReason { get; set; }
        /// <summary>
        /// 是否可退款
        /// </summary>
        public bool CanCancelRefund { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType DeliverType { get; set; }

        /// <summary>
        /// 退货文案
        /// </summary>
        public string RefundText { get; set; }

        /// <summary>
        /// 物流公司
        /// </summary>
        public string ECompnay { get; set; }

        /// <summary>
        /// 物流单号
        /// </summary>
        public string ENumber { get; set; }

        /// <summary>
        /// 退运费
        /// </summary>
        public decimal BackPostFee { get; set; }

        /// <summary>
        /// 自动退款时间
        /// </summary>
        public DateTime? AutoRejectTime { get; set; }

        /// <summary>
        /// 是否需要填写物流信息 目前只有享库存的商品不需要填写 默认为true需要填写
        /// </summary>
        public bool WriteLogistics { get; set; }

        public ApplyRefundResponse() {
            WriteLogistics = true;
        }
    }
}
