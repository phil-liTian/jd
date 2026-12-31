
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 微信公众平台配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinMpConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 公帐名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 公帐类型（1：订阅号，2：服务号）
        /// </summary>
        public int MpType { get; set; }

        /// <summary>
        /// 是否开通微信支付
        /// </summary>
        public bool IsPayAble { get; set; }

        /// <summary>
        /// 是否开通模板消息（强推消息）
        /// </summary>
        public bool IsMessageAble { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long? ParkID { get; set; }

        /// <summary>
        /// 微信开放平台AppID
        /// </summary>
        public string sAppID { get; set; }
        /// <summary>
        /// 微信开放平台AppSecret
        /// </summary>
        public string sAppSecret { get; set; }

        /// <summary>
        /// 微信开发接口AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 微信开发接口AppSecret
        /// </summary>
        public string AppSecret { get; set; }

        /// <summary>
        /// 消息回调身份令牌-根据此参数区分微信公帐账号
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 第三方平台Appid
        /// </summary>
        public int IsAuthorized { get; set; }

        /// <summary>
        /// 授权方appid
        /// </summary>
        public string Authorizer_Appid { get; set; }

        /// <summary>
        /// 授权方令牌
        /// </summary>
        public string Authorizer_Access_Token { get; set; }

        /// <summary>
        /// 刷新令牌（在授权的公众号具备API权限时，才有此返回值），刷新令牌主要用于公众号第三方平台获取和刷新已授权用户的access_token
        /// </summary>
        public string Authorizer_Refresh_Token { get; set; }

        /// <summary>
        /// 消息回调地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 本地/非微信环境下测试时使用的用户OpenID
        /// </summary>
        public string TestUserOpenID { get; set; }

        /// <summary>
        /// 账号所属类型（1：商场；2：商家；3：停车场）
        /// </summary>
        public int BelongType { set; get; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { set; get; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { set; get; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { set; get; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { set; get; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { set; get; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { set; get; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { set; get; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { set; get; }

        /// <summary>
        /// 是否获取OpenID
        /// </summary>
        public bool IsFetchOpenID { set; get; }

        /// <summary>
        /// 是否自动注册
        /// </summary>
        public bool IsAutoRegisterInMp { set; get; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Authorizer_Access_TokenUpdateTime;

        /// <summary>
        /// 构造函数
        /// </summary>
        public WeixinMpConfig()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            IsAuthorized = 0;
        }
    }
}
