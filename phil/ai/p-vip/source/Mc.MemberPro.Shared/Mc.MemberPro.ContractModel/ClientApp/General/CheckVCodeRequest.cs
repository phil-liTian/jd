using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.General
{
    /// <summary>
    /// 验证验证码 入参DTO
    /// </summary>
    public class CheckVCodeRequest : VCodeBaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户输入验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 验证码标识
        /// </summary>
        public string Keyword { get; set; }
    }
}
