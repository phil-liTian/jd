using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Task
{
    public class MPMessageTask : IEntity<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public List<long> UserIDs { get; set; }

        /// <summary>
        /// 消息模板类型 
        /// </summary>
        public MPMessageType TemplateMsgType { get; set; }

        /// <summary>
        /// 发送消息内容 
        /// </summary>
        public string JsonStr { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 返回结果信息
        /// </summary>
        public string Msg { get; set; }

        public DateTime CreateTime{ get; set; }

        public DateTime UpdateTime { get; set; }

        public MPMessageTask() {
            this.Status = Status.Normal;
            this.CreateTime = DateTime.Now;
        }
    }
}
