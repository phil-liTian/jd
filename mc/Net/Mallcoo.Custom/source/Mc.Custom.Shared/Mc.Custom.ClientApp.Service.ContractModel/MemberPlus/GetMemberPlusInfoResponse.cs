using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberPlus
{
    public class GetMemberPlusInfoResponse : ResponseModel<MemberPlusInfo>
    {

    }
    public class MemberPlusInfo
    {
        ///
        /// 摘要:
        ///     用户手机号
        public string Mobile { get; set; }
        ///
        /// 摘要:
        ///     身份证号
        public string IDNumber { get; set; }
        ///
        /// 摘要:
        ///     真实姓名（与“身份证号”对应）
        public string RealName { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }
        /// <summary>
        /// 首次购买时间
        /// </summary>
        public DateTime FirstBuyTime { get; set; }
        /// <summary>
        /// 状态 2为生效
        /// </summary>
        public int MemberPlusStatus { get; set; }
    }
}
