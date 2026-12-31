using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 付费会员Model
    /// </summary>
    public class MemberPlusModel
    {
        /// <summary>
        /// 商场是否可使用付费会员应用（true：可使用，false：不能使用）
        /// </summary>
        public bool IsGranted { get; set; }
        /// <summary>
        /// 商场配置的付费会员名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 购买协议显示名称
        /// </summary>
        public string AgreementName { get; set; }
    }

    public class GetMemberPlusConfigResponse : ResponseModel<MemberPlusModel>
    {

    }

    public class GetMemberPlusConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
