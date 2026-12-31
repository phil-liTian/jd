using Raven.Rpc.IContractModel;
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
    public class WxMiniIdentityRequest : RequestModel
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
