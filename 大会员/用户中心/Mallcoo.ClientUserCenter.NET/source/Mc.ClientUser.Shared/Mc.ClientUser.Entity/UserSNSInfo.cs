#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// SNS用户，索引字段 MalID，UserID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserSNSInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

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
        /// 状态 
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 微信产品标识
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
         
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// LogicID
        /// </summary>
        public long? LogicID { get; set; }

        public UserSNSInfo()
        {
            CreateTime = UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="OauthID"></param>
        /// <param name="SNSEnum"></param>
        /// <param name="AccessToken"></param>
        /// <param name="RefreshToken"></param>
        /// <param name="Verified"></param>
        public UserSNSInfo(string OauthID, SNSType SNSEnum, string AccessToken = null, string RefreshToken = null, bool Verified = false)
        {
            this.OauthID = OauthID;
            this.SNSEnum = SNSEnum;
            this.AccessToken = AccessToken;
            this.RefreshToken = RefreshToken;
            this.Verified = Verified;
            this.Status = Status.Normal;
        }
    }
}
