using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public sealed class AliPayCardUpdateResult : ResponseModel
    {
        public bool IsSkipped { get; set; }
        public bool IsPermanentFailure { get; set; }
    }
}
