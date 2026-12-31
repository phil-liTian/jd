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
    /// 拆分支付合单分账任务实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingReturnSplitTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 分账
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
