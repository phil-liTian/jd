using Mc.PayCenter.Entity.TaskModel;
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
    /// 合并订单补差业务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyCombineOrderTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 合并订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 是否是合并订单，这边兼容另外一种情况，单支付单的重试补差业务
        /// </summary>
        public bool IsCombineOrder { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }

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
