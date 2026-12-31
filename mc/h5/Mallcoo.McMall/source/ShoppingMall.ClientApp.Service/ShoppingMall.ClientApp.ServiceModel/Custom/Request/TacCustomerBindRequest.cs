using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 三五好友组局 yod绑定关系
    /// </summary>
    public class TacCustomerBindRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 二维码唯一码
        /// </summary>
        public string Code { get; set; }
    }
}
