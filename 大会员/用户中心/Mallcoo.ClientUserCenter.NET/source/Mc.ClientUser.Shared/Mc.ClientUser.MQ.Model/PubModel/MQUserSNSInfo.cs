using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model
{
    /// <summary>
    /// 事件
    /// </summary>
    public class MQUserSNSInfo
    {
        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 所在商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 首次生成的UserID，用于数据合并后的记录
        /// </summary>
        public long UserID_Bac { get; set; }
        /// <summary>
        ///  微信第三方托管唯一ID
        /// </summary>
        public string UnionID { get; set; }
        /// <summary>
        /// 各个授权SNS的唯一标识
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 微信公众账号ID（含义和WeixinID一下，标准版使用）
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS的类别
        /// </summary>
        public SNSType SNSEnum { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string RefreshToken { get; set; }
        /// <summary>
        /// 微博认证
        /// </summary>
        public bool Verified { get; set; }
        /// <summary>
        /// 微信产品标识
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 事件类型(0:绑定，1:解绑)
        /// </summary>
        public int EventType { get; set; }
        /// <summary>
        ///记录创建时间(发布订阅时间)
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
