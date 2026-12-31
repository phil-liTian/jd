using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{

    /// <summary>
    /// 更新寄送单物流信息
    /// </summary>
    public class UpdateDeliveryAddressRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 寄送单ID
        /// </summary>
        public long DeliveryID { get; set; }

        /// <summary>
        /// 用户收货地址ID
        /// </summary>
        public long UserAddressID { get; set; }
    }
}
