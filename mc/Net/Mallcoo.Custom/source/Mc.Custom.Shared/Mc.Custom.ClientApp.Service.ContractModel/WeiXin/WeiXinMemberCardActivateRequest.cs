using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinMemberCardActivateRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string encrypt_code { get; set; }
        public string card_id { get; set; }
        public string openid { get; set; }
        public string activate_ticket { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
