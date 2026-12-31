using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    public class ReceiveFYHAwardRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// Uid
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string CardCode { get; set; }
    }
}
