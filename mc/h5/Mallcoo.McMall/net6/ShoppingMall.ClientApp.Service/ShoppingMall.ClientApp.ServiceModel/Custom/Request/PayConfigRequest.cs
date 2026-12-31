using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取线下汇款页面数据
    /// </summary>
    public class PayConfigRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 是否是批量定制单
        /// </summary>
        public bool IsBatchOrder { get; set; } = false;
    }
}
