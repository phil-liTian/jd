using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel.AppAuth.Request
{
    /// <summary>
    /// 验证短信验证码请求
    /// </summary>
    public class CheckCodeRequest
    {
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 是否首次登录
        /// </summary>
        public bool IsFirstLogin { get; set; }
    }
}
