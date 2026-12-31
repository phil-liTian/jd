using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct
{
    /// <summary>
    /// 确认领券弹窗 接口入参
    /// </summary>
    public class ConfirmGetCouponRequest : RequestModel
    {
        /// <summary>
        /// 品鉴会ID
        /// </summary>
        public string TacID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
