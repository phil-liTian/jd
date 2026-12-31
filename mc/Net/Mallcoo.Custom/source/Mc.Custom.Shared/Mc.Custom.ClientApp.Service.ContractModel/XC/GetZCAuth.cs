using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class GetZCAuthRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
    }

    public class GetZCAuthResponse : ResponseModel<GetZCAuthModel>
    { }

    public class GetZCAuthModel
    {
        public string sysNum { get; set; }
        public string token { get; set; }
    }
}
