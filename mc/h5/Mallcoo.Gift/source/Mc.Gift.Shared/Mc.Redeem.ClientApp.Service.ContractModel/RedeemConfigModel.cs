using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.ClientApp.Service.ContractModel
{
    public class RedeemConfigResponse : ResponseModel<RedeemConfigModel>
    {

    }
    public class RedeemConfigModel
    {
        /// <summary>
        ///头图
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 兑换须知
        /// </summary>
        public string ExchangeNotes { get; set; }
    }

    public class RedeemConfigRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
    }
}
