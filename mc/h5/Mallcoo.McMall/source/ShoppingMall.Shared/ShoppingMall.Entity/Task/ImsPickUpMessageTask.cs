using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// IMS推送公共任务表
    /// TODO: 表命名尚存问题，使用了特定的需求描述字段PickUp
    /// </summary>
    [BsonIgnoreExtraElements]
    public  class ImsPickUpMessageTask : IEntity<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public IMSMessageType IMSMessageType { get; set; }

        /// <summary>
        /// 消息推送必要数据
        /// </summary>
        public string JsonStr { get; set; }

        /// <summary>
        /// 错误内容
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ImsPickUpMessageTask()
        {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
