using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Request
{
    /// <summary>
    /// 合成酒瓶动画 接口入参
    /// </summary>
    public class ComposedAnimationRequest : RequestModel
    {
        /// <summary>
        /// 品鉴会活动ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒局ID
        /// </summary>
        public long TaID { get; set; }
    }
}
