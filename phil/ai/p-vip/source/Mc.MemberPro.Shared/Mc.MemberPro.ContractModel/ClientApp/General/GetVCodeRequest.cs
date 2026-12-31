using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.General
{
    /// <summary>
    /// 获取验证码 入参DTO
    /// </summary>
    public class GetVCodeRequest : VCodeBaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 图形验证码高度
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 图形验证码宽度
        /// </summary>
        public int Width { get; set; }
        
        /// <summary>
        /// 手机号(图形验证不需要可省略)
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 短信验证码内容，需要包含{0}占位符号
        /// </summary>
        public string MsgContent { get; set; }

        public GetVCodeRequest()
        {
            Height = 24;
            Width = 75;
        }
    }
}
