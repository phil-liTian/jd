using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下渠道开卡流水
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OfflineChannelCardFlow : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>商场ID</summary>
        public long MallId { get; set; }

        /// <summary>用户ID</summary>
        public long UserId { get; set; }

        /// <summary>渠道用户标识（会员卡code）</summary>
        public string ChannelUserId { get; set; }

        /// <summary>线下支付渠道</summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>会员卡模板ID（card_id）</summary>
        public string CardId { get; set; }

        /// <summary>激活场景：NEW_ACTIVATE / RECOVER</summary>
        public string ActivateScene { get; set; }

        /// <summary>入会来源商户号（member_source_mchid，反查 mallId 用）</summary>
        public string MemberSourceMchId { get; set; }

        /// <summary>是否推送用户中心（member_source_mchid 非空为 true，为空为 false）</summary>
        public bool IsPush { get; set; }

        /// <summary>开卡扩展信息（完整保存微信原始回调数据）</summary>
        public BsonDocument Extend { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 微信会员卡激活扩展信息（对应文档解密后所有字段）
    /// </summary>
    public class WxMemberCardActivateExtendInfo
    {
        public string EventType { get; set; }      
        public string CardId { get; set; }          
        public string Code { get; set; }             
        public string EventTime { get; set; }         
        public string ActivateScene { get; set; }      
        public string OpenId { get; set; }            
        public string UnionId { get; set; }           
        public string OuterStr { get; set; }         
        public string MemberSourceMchId { get; set; } 
        public string MemberSourceAppId { get; set; } 
        public string MemberSourceOpenId { get; set; } 
    }
}