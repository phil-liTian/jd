using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class GetMallCardDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        public string UID { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 随机字符串，8位
        /// </summary>
        public string A { get; set; }
        /// <summary>
        /// 签名 使用HMAC_SHA256
        /// </summary>
        public string Sign { get; set; }
    }
}
