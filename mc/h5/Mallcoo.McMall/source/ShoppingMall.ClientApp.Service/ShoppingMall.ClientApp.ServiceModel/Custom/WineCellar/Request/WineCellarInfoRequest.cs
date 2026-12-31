using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Request
{
    /// <summary>
    /// 获取酒窖 相关信息
    /// </summary>
    public class WineCellarInfoRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }
    }
}
