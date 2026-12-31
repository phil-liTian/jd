using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class OpenIDMiniOpenIDCModel
    {
        /// <summary>
        /// 公众号OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
    }
}
