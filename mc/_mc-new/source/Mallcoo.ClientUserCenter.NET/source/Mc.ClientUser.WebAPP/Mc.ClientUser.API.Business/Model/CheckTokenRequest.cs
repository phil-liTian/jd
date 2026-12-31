using Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.Business.Model
{
    public class CheckTokenRequest : RequestModel
    {
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}