using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动支付通知任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActNotifyTask : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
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
        /// 重试次数剩余次数【默认3次】
        /// </summary>
        public int RetryOverCount { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 预计执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ActNotifyTask()
        {
            ExecuteStatus = 1;
            RetryOverCount = 3;
            CreateTime = DateTime.Now;
        }
    }
}
