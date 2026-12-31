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
    /// C端自提到期提醒消息推送任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ClientPickUpRemindMsgTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public string OrderNO { get; set; }
        /// <summary>
        /// 订单数据
        /// </summary>
        public List<Item> Items { get; set; }

        /// <summary>
        /// 返回结果信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 推送用户
        /// </summary>
        public long UserID { get; set; }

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

        public ClientPickUpRemindMsgTask() {
            CreateTime = UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }
    }

    [BsonIgnoreExtraElements]
    public class Item
    {
        /// <summary>
        /// orderDetailID
        /// </summary>
        public long OrderDetailID { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// 自提地点
        /// </summary>
        public string PickUpAddress { get; set; }
        /// <summary>
        /// 自提截止时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PickUpExpire { get; set; }
        /// <summary>
        /// 消息推送执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecutTime { get; set; }
        
        public Mallcoo.Lib.Enum.Status Status { get; set; }
    }
}
