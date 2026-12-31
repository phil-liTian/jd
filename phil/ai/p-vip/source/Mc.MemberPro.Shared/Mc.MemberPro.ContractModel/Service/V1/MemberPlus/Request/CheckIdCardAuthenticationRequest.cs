using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 身份证认证 请求DTO
    /// </summary>
    public class CheckIdCardAuthenticationRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 认证用户的UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 真实姓名（与“身份证号”对应）
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }
    }
}
