using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    public class GiftPayOrderResquest : RequestModel
    {
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        public long UID { get; set; }
    }

    /// <summary>
    /// 支付单
    /// </summary>
    public class GiftPayOrderResponse:ResponseModel<PayOrderModel>
    {

    }

    public class PayOrderModel
    {
        /// <summary>
        /// 支付状态
        /// </summary>
        public int PayStatus { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 扣减积分
        /// </summary>
        public double  Bonus { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>

        public string PayOrderId { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }
    }
}
