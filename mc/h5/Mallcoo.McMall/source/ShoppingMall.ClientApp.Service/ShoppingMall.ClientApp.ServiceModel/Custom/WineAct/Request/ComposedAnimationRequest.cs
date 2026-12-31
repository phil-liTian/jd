using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineAct.Request
{
    /// <summary>
    /// 合成酒瓶动画 接口入参
    /// </summary>
    public class ComposedAnimationRequest : RequestModel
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
