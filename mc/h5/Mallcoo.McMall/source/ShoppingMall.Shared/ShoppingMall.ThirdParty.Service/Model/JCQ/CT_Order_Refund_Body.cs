using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_Order_Refund_Body
    {
        public long orderId { get; set; }

        public string refundTime { get; set; }

        /// <summary>
        /// 京东服务单号,对应Refund3TPMapping的ServiceId,具有唯一性
        /// </summary>
        public string serviceNumber { get; set; }

        /// <summary>
        /// 订单消息类型 1 代表售后退款 2 代表取消退款 3 订单多支付退款 4 余额提现 5 整单二次退款
        /// </summary>
        public int refundType { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal refundFee { get; set; }

        public string channelOrderId { get; set; }

        public long dParentOrderId { get; set; }

        public string refundId { get; set; }

        /// <summary>
        /// 退款商品
        /// </summary>
        public List<CT_Order_Sku> skuList { get; set; }
    }
}
