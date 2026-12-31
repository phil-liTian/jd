using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    /// <summary>
    /// 储值卡绑定
    /// </summary>
    public class BindSvcCardRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 储值卡号信息 |分割
        /// </summary>
        public string SvcCardData { get; set; }
    }
}
