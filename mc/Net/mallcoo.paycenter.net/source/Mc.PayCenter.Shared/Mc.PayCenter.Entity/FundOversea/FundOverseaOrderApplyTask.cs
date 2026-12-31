using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 创建资金出境申请任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaOrderApplyTask : TaskBase, IEntity<string>
    {
        /// <summary>
        /// 订单id
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 执行间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
