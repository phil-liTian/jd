using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.User.Model
{
    public class JdMiniIdentityModel
    {
        /// <summary>
        /// 接口调用令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 授权用户唯一标识
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// xid
        /// </summary>
        public string XId { get; set; }
    }
}
