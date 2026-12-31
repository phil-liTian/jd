using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 获取批量定制-定制汇总信息接口入参
    /// </summary>
    public class GetBCOrderSummaryRequest : RequestModel
    {
        /// <summary>
        ///批量定制订单ID
        /// </summary>
        public long BCOrderId { get; set; }
    }
}
