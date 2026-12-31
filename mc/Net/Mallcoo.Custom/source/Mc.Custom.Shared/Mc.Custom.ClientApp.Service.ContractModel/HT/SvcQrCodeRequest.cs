using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    public class SvcQrCodeRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 储值支付:1  积分支付:2
        /// </summary>
        public int Type { get; set; } = 1;
    }
}
