using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class PluginListRequest : RequestModel
    {
        public string AppId { get; set; }

        public long WxMiniAppId { get; set; }
    }
}
