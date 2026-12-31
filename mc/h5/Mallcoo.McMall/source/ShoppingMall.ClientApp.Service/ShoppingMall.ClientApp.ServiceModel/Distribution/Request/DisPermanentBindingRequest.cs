using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Distribution.Request
{
    /// <summary>
    /// 分销员永久绑定接口入参
    /// </summary>
    public class DisPermanentBindingRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }
    }
}
