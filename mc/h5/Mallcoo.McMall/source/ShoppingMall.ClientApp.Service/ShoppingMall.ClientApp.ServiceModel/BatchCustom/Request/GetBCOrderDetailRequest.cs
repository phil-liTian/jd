using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 获取批量定制订单详情接口入参
    /// </summary>
    public class GetBCOrderDetailRequest : RequestModel
    {
        /// <summary>
        ///批量定制订单ID【订单列表跳转进来】
        /// </summary>
        public long BCOrderId { get; set; } 

        /// <summary>
        /// 订单交易表编号【支付成功回调】
        /// </summary>
        public string OrderTradeNo { get; set; }
    }
}
