using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Request
{
    /// <summary>
    /// 获取分享给我的酒局
    /// </summary>
    public class GetShareWineRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局活动ID
        /// </summary>
        public long WaID { get; set; }
    }
}
