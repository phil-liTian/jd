using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.General
{
    /// <summary>
    /// 获取验证码 出参DTO
    /// </summary>
    public class GetVCodeModel
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// 图形验证码时生成的GUID
        /// </summary>
        public string Keyword { get; set; }
    }
}
