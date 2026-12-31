using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{

    public class LogInOutRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }

    public class LogInModel
    {
        /// <summary>
        /// 设置的COOKIE的value值，建议128长度字符串
        /// </summary>
        public string cookie_value { get; set; }
        /// <summary>
        /// 设置的COOKIE的key值，建议128长度字符串
        /// </summary>
        public string cookie_key { get; set; }
        /// <summary>
        /// 访问token，携带用户信息，有效期7天
        /// </summary>
        public string access_token { get; set; }
    }
}