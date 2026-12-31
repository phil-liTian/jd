using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Task
{
    /// <summary>
    /// 更新渠道商户状态任务
    /// </summary>
   public class UpdateChannelShopStateTask : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public ApplyMentChannel ApplyMentChannel { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public UpdateChannelShopStateTaskStatus Status { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteInTime { get; set; }
        /// <summary>
        /// 已经重试次数
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// 执行记录
        /// </summary>
        [BsonIgnoreIfNull]
        public List<ExecuteRecord> ExecuteRecord { get; set; }


        public UpdateChannelShopStateTask()
        {
            Status = UpdateChannelShopStateTaskStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 执行记录
    /// </summary>
    public class ExecuteRecord
    {

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public UpdateChannelShopStateTaskStatus Status { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
    }


    /// <summary>
    /// 更新渠道商户状态
    /// </summary>
    [Description("更新渠道商户状态")]
    public enum UpdateChannelShopStateTaskStatus : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        ExecuteIn = 2,

        /// <summary>
        /// 更新成功
        /// </summary>
        [Description("更新成功")]
         Success = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 4,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Expired = 5,
    }
}
