using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class XTDWeixinMiniUserStateRequest
    {
        /// <summary>
        /// appid
        /// </summary>
        public string  AppId { get; set; }
        /// <summary>
        /// openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }
    }
}
