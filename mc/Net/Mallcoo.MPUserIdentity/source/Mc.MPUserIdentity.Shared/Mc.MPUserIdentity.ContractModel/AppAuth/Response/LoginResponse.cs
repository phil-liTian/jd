using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.AppAuth.Response
{
    public class LoginResponse
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 密码（密文）
        /// </summary>
        public string PassWord { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户所属商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否首次登录
        /// </summary>
        public bool IsFirstLogin { get; set; }
        /// <summary>
        /// 是否强制修改密码
        /// </summary>
        public int ForceModifyPw { get; set; }
        /// <summary>
        /// 是否需要验证手机号（二次认证）
        /// </summary>
        public bool IsCheckPhoneForLogin { get; set; }
        /// <summary>
        /// 是否需要验证令牌（二次认证）
        /// </summary>
        public bool IsCheckAuthCode { get; set; }
        /// <summary>
        /// 是否保持登录
        /// </summary>
        public bool IsPersistent { get; set; }
        /// <summary>
        /// 保持登录时间
        /// </summary>
        public int PersistentDays { get; set; }
        /// <summary>
        /// Ticket（跨域专用）
        /// </summary>
        public string Ticket { get; set; }
    }
}
