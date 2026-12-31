using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinGetUserCardListRequest : RequestModel
    {
        public long MallID { get; set; }
        public string openID { get; set; }
    }
}
