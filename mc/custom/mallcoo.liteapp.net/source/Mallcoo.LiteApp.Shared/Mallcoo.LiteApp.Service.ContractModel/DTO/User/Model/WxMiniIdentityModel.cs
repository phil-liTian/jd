using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    /// <summary>
    /// 获取小程序身份
    /// </summary>
    public class WxMiniIdentityModel
    {
        /// <summary>
        /// 小程序环境的openid
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 小程序的unionid
        /// </summary>
        public string UnionId { get; set; }
    }
}
