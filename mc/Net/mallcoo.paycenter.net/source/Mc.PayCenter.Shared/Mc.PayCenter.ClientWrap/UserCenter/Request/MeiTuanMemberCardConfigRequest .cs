using Mc.Common.Service.ContractModel;

namespace Mc.PayCenter.ClientWrap.UserCenter.Request
{
    public class MeiTuanMemberCardConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}
