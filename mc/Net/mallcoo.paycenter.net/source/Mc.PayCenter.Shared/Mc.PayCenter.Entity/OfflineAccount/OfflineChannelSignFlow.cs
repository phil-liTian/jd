using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下渠道签约流水
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OfflineChannelSignFlow : IAutoIncr<long>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelUserId { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>
        /// 签约状态
        /// </summary>
        public AuthorizeState AuthorizeState { get; set; }

        /// <summary>
        /// 店铺ID，此字段为签约来源相关缓存记录
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 签约小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 签约扩展
        /// </summary>
        public BsonDocument Extend { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后更新时间，为了让bi同步数据
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }


    /// <summary>
    /// 微信商圈2.0下线签约流水
    /// </summary>
    public class WxbcVTwoOfflineSignFlow
    {
        /// <summary>
        /// 授权类型
        /// </summary>
        public string AuthType { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }


        /// <summary>
        /// 会员卡code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 用户标识
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 入会有礼活动ID（小白盒拉新场景，用于幂等）
        /// </summary>
        public string ActivityId { get; set; }

        /// <summary>
        /// 入会有礼奖励积分数（小白盒拉新场景）
        /// </summary>
        public int RewardPoints { get; set; }
    }
}

