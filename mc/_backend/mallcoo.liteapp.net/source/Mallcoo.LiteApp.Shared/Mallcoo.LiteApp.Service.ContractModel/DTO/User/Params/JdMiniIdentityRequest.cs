using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.User.Params
{
    public class JdMiniIdentityRequest
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 小程序环境中获取到的身份code
        /// </summary>
        public string AuthCode { get; set; }
    }
}
