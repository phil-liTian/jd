using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 消息推送配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MessageConfig : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 消息推送配置
        /// </summary>
        public List<MessageConfigItem> Configs { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MessageConfig()
        {
            Configs = new List<MessageConfigItem>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }

    /// <summary>
    /// 商场配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MessageConfigItem
    {

        /// <summary>
        /// 消息推送模板类型 1 提前多少天& 提前少小时   2 仅提前少小时
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public ClientMessageType MessageType { get; set; }

        /// <summary>
        /// 推送类型 1 提前多少天 2 提前少小时
        /// </summary>
        public int PushType { get; set; }

        /// <summary>
        /// 多少天 
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// 多少小时
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// 时间点
        /// </summary>
        public string Time { get; set; }
    }
}
