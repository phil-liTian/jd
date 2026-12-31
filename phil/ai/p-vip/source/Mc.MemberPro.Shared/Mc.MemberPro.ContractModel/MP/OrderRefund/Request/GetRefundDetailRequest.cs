using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 获取退单详情 接口入参
    /// </summary>
    public class GetRefundDetailRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID【传入则获取其对应的最新一条退单信息】
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款单编号【此为最优先值，传入则获取ID对应的退单信息】
        /// </summary>
        public string RefundNo { get; set; }
    }
}
