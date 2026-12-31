using Raven.Rpc.IContractModel;

namespace Mc.MeiTuan.ContractModel
{
    public class SessionAuthorizationRequest : RequestModel
    {
        public long MallID { get; set; }

        public string AuthCode { get; set; }

        public string RedirectUrl { get; set; }
    }
}
