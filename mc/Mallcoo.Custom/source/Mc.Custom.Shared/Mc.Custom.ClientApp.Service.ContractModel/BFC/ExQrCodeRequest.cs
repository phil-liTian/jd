using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    public class ExQrCodeRequest : RequestModel
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
    }
}
