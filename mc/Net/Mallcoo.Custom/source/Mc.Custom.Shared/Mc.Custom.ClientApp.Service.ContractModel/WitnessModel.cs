using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class WitnessRequest: RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
    }
}
