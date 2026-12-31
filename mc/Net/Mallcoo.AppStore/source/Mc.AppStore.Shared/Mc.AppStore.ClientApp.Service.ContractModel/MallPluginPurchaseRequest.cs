using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.AppStore.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 商场插件购买集合集合
    /// </summary>
    public class MallPluginPurchaseRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用ID集合
        /// </summary>
        public List<long> PIDList { get; set; }
    }
}
