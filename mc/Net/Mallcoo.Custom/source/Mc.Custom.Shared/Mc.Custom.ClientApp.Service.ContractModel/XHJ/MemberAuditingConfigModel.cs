using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XHJ
{
    /// <summary>
    /// 新鸿基会员提交审核配置
    /// </summary>
    public class MemberAuditingConfigModel
    {
        /// <summary>
        /// 需要审核的卡级
        /// </summary>
        public List<long> NeedAuditCardTypeIDs { get; set; }
        /// <summary>
        /// 不需要审核的卡级
        /// </summary>
        public List<long> NotAuditCardTypeIDs { get; set; }
        /// <summary>
        /// 特邀卡级ID
        /// </summary>
        public long InviteAuditCardTypeID { get; set;}
    }
}
