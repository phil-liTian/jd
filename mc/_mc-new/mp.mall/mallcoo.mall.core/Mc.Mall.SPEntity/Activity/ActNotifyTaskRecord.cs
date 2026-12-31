using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.Activity
{
    /// <summary>
    /// 活动支付通知任务记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActNotifyTaskRecord : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 通知类型【1、支付通知；2、退款回调通知】
        /// </summary>
        public int NotifyType { get; set; }
        /// <summary>
        /// 支付中心单号
        /// </summary>
        public string PayCenterOrderID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 执行状态【0、初始化；1、排队中；2、执行中；3、成功；4、失败；5、完成】
        /// </summary>
        public int ExecuteStatus { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 创建时间【任务执行完成时间】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


    }
}
