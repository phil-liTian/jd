using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 券过期后通知相关业务系统 任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponExpiredNoticeTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 渠道分类ID
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理）
        /// </summary>
        public bool IsProcess { get; set; }

        /// <summary>
        /// 请求结果
        /// Key：请求的业务系统标识（团购、……）
        /// Value：请求的业务系统是否成功（True：成功）
        /// 注：做简单的任务分发，如果有部分业务系统调用失败，则下次只调用失败的部分业务系统
        /// </summary>
        public Dictionary<string, bool> RequestResult { get; set; }

        /// <summary>
        /// 请求描述
        /// 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_请求参数}
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 响应描述
        /// 格式：{调用批次（1,2,3,……）}_{RequestResult.Key（业务标识）_响应参数}
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造函数初始化基础参数值
        /// </summary>
        public CouponExpiredNoticeTask()
        {
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
            IsProcess = false;
        }
    }
}
