using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 订单同步
    /// </summary>
    public class ParkFeeOrderSyncModel
    {

    }

    public class ParkFeeOrderSyncRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string UserID { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
    }

    public class ParkFeeOrderSyncResponse : ResponseModel<ParkFeeOrderSyncModel>
    {

    }

}
