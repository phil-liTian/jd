using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 取消活动报名入参
    /// </summary>
    public class CancelActivitySignRequest : RequestModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 取消类型【1、未支付取消；2、已支付待审核取消】
        /// </summary>
        public int CancelType { get; set; }
    }

    /// <summary>
    /// 取消活动结果
    /// </summary>
    public class CancelActivitySignResponse : ResponseModel<CancelActivitySignModel> { }

    public class CancelActivitySignModel
    {
        /// <summary>
        /// 取消结果
        /// </summary>
        public bool CancelResult { get; set; }
    }

    /// <summary>
    /// 申请退款入参
    /// </summary>
    public class RefundOrderRequest : RequestModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 是否取消申请退款
        /// </summary>
        public bool IsCancelRefund { get; set; } = false;
    }

    /// <summary>
    /// 申请退款
    /// </summary>
    public class RefundOrderResponse:ResponseModel<RefundOrderModel>
    {

    }
    /// <summary>
    /// 申请退款结果实体
    /// </summary>
    public class RefundOrderModel
    {
        /// <summary>
        /// 申请结果
        /// </summary>
        public bool RefundResult { get; set; }

        /// <summary>
        /// 失败结果描述
        /// </summary>
        public string RefundReason { get; set; }
    }
}
