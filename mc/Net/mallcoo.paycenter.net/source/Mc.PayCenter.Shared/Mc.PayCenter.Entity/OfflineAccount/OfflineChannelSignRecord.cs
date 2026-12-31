using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下渠道签约数据
    /// </summary>
    public class OfflineChannelSignRecord : IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 店铺ID，此字段为签约来源相关缓存记录
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>
        /// 签约小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 签约扩展
        /// </summary>
        public BsonDocument Extend { get; set; }

        /// <summary>
        /// 签约状态
        /// </summary>
        public AuthorizeState AuthorizeState { get; set; }

        /// <summary>
        /// 签约时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuthorizeTime { get; set; }

        /// <summary>
        /// 解约时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DeauthorizeTime { get; set; }

        /// <summary>
        /// 渠道用户Id
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 最后更新时间，为了让bi同步数据
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 微信商圈2.0线下签约扩展
    /// </summary>
    public class WxMallVTwoOfflineSignRecordExtend
    {
        /// <summary>
        /// 小程序OpenId
        /// </summary>
        public string MiniOpenId { get; set; }
    }

}
