using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class UserSNSTokenCModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// APPID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 第三方授权码
        /// </summary>
        public string AuthCode { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }

    public class UserSNSTokenNotifyRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// APPID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 第三方授权码
        /// </summary>
        public string AuthCode { get; set; }
    }

    public class GetUserSNSTokenRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// APPID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 第三方授权码
        /// </summary>
        public string AuthCode { get; set; }
    }

    public class GetUserSNSTokenResponse : ResponseModel<UserSNSTokenCModel>
    {

    }
}
