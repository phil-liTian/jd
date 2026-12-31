using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace Mallcoo.OPService.Entity
{
    /// <summary>
    /// 第三方授权关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppAuth: BaseCommonEntity
    {
        /// <summary>
        /// 授权关联商场信息列表
        /// </summary>
        public List<AppAuthMallInfo> MallInfos { get; set; }

        /// <summary>
        /// 开发者的账号（服务商账号）
        /// </summary>
        public string ISVAccount { get; set; }

        /// <summary>
        /// 开发者的appid（服务商账号）
        /// </summary>
        public string ISVAppID { get; set; }

        /// <summary>
        /// 支持宝口碑商圈的mallid
        /// </summary>
        public string AliMallID { get; set; }
        /// <summary>
        /// 支持宝口碑商圈的mallname
        /// </summary>
        public string AliMallName { get; set; }

        #region 支付宝商圈（原命名为天猫云Mall商圈）
        /// <summary>
        /// 支付宝商圈MallID
        /// </summary>
        [Obsolete]
        public string TMallID { get; set; }

        /// <summary>
        /// 支付宝商圈MallName
        /// </summary>
        [Obsolete]
        public string TMallName { get; set; }
        #endregion

        #region 支付宝返回字段
        /// <summary>
        /// 授权商户的appid
        /// </summary>
        public string AuthAppId { get; set; }
        /// <summary>
        /// 授权商户的PID（支付宝返回字段名为UserId）。商圈PID（partnerId），见拓展商户管理列表中的使用者ID
        /// </summary>
        public string AuthPID { get; set; }
        /// <summary>
        /// 应用授权令牌
        /// </summary>
        public string AppAuthToken { get; set; }

        /// <summary>
        /// 刷新令牌
        /// </summary>
        public string AppRefreshToken { get; set; }

        /// <summary>
        /// 应用授权令牌的有效时间（从接口调用时间作为起始时间），单位到秒
        /// </summary>
        public long ExpiresIn { get; set; }

        /// <summary>
        /// 刷新令牌的有效时间（从接口调用时间作为起始时间），单位到秒
        /// </summary>
        public long ReExpiresIn { get; set; }
        #endregion

        /// <summary>
        /// 商场应用的支付宝公钥(目前用于天猫云mall联名会员卡交易验签)
        /// </summary>
        public string AlipayPublickKey { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public OpPlatform PlatForm { get; set; }

        /// <summary>
        /// 业务类型列表
        /// </summary>
        public List<int> AppTypes { get; set; }

        /// <summary>
        /// 是否集团会员卡业务（AppTypes存在集团会员卡业务时，此字段为true，否则为false）
        /// </summary>
        public bool IsMallGroupMemberAppType { get; set; }

        /// <summary>
        /// 服务市场服务授权授权时间戳（单位为毫秒），auth_time决定是否更新现有令牌。
        /// 对于服务市场服务授权，此字段值来自于授权通知，新授权通知的auth_time时间更晚的才更新。
        /// </summary>
        [Obsolete]
        public long AuthTime { get; set; }

        /// <summary>
        /// 令牌更新时间，包含首次授权情况。
        /// 对于支付宝商圈授权，获取令牌接口没有返回授权时间，此字段取值为授权时本地时间。
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TokenUpdateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 商场应用的接口内容加密密钥（AES）
        /// </summary>
        public string AuthAppEncryptKey { get; set; }

        /// <summary>
        /// 是否已激活，false未激活，true已激活。授权时未激活，保存后激活
        /// </summary>
        public bool Actived { get; set; }

        public AppAuth()
        {
            AppTypes = new List<int>();
            MallInfos = new List<AppAuthMallInfo>();
        }
    }

    /// <summary>
    /// 授权关联商场信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppAuthMallInfo
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝商圈MallID（是由AuthApp原TMallID字段迁移过来的）
        /// </summary>
        public string AlipayMallID { get; set; }

        /// <summary>
        /// 支付宝商圈MallName（是由AuthApp原TMallName字段迁移过来的）
        /// </summary>
        public string AlipayMallName { get; set; }
    }
}
