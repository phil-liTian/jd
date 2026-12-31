using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    [BsonIgnoreExtraElements]
    public class AccountRouteConfig:IEntity<String>
    {
        /// <summary>
        /// 主键 mallid_appid
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 应用ID
        /// </summary>
        public int AppId { get; set; }
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleId { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 应用系统
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// 账号类型
        /// </summary>
        public AccountType AccountType { get; set; }
        /// <summary>
        /// 账号名称
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 账号ID生成格式
        /// </summary>
        public string IdFormat { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 是否支持退款
        /// </summary>
        public bool? AllowRefund { get; set; }
        /// <summary>
        /// 允许的支付渠道
        /// </summary>
        public List<PayChannel> Channels { get; set; }
        /// <summary>
        /// APP允许的支付渠道
        /// </summary>
        public List<PayChannel> AppChannels { get; set; }

        /// <summary>
        /// Web允许的支付渠道
        /// </summary>
        public List<PayChannel> WebChannels { get; set; }
        /// <summary>
        /// 微信允许的支付渠道
        /// </summary>
        public List<PayChannel> WechatChannels { get; set; }
        /// <summary>
        /// 支付宝允许的支付渠道
        /// </summary>
        public List<PayChannel> AliChannels { get; set; }
        public List<ChannelGroupInfo> AllowGroups { get; set; } 
        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者用户ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 更新者用户ID
        /// </summary>
        public long UpdaorUserId { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public string Updator { get; set; }

        public AccountRouteConfig()
        {
            this.Channels = new List<PayChannel>();
        }
    }
    [BsonIgnoreExtraElements]
    public class ChannelGroupInfo
    {
        /// <summary>
        /// 数据来源平台 枚举值
        /// </summary>
        public int PlatEnum { get; set; }
        /// <summary>
        /// 数据来源名称
        /// </summary>
        public string PlatName { get; set; }
        /// <summary>
        /// 支付组信息
        /// </summary>
        public List<GroupSelect> GroupSelects { get; set; } 
    }
    [BsonIgnoreExtraElements]
    public class GroupSelect
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public bool Selected { get; set; }
    }
}
