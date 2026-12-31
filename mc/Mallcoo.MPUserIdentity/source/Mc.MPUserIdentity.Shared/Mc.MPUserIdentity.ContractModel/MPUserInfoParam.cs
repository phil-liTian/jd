using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 修改后台用户相关信息
    /// </summary>
    public class MPUserInfoParam
    {
        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户图像
        /// </summary>
        public string UserImg { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 手机号（新的手机号）
        /// </summary>
        public string NewMobile { get; set; }

        /// <summary>
        /// 手机号（之前手机号）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 修改手机的验证码
        /// </summary>
        public string MobileCode { get; set; }
    }
}
