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
    /// 后台发券调用发券接口请求任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MPSendRequestTask : IEntity<string>
    {
        /// <summary>
        /// 后台发券详情ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 后台发券模板ID（后台发券任务ID）
        /// </summary>
        [BsonElement(MPPutInCouponRule.MPPICRID)]
        public long MPPutInCouponRuleID { get; set; }

        /// <summary>
        /// 发券接口入参Json字符串
        /// </summary>
        public string CouponRequestJson { get; set; }

        /// <summary>
        /// 发券接口回参Json字符串
        /// </summary>
        public string CouponResponseJson { get; set; }

        /// <summary>
        /// 对应的用户信息集合Json字符串
        /// </summary>
        public string UserItemListJson { get; set; }

        /// <summary>
        /// 对应的详细投放信息集合
        /// </summary>
        public string PICMListJson { get; set; }

        /// <summary>
        /// 是否执行成功（true：成功，false：失败）
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 是否已锁定（true：锁定，false：未锁定）
        /// 注：任务执行时，会将此列置为true
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 锁定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 推送到hangfire中是否失败了（true：失败，false：没失败）
        /// </summary>
        public bool IsHFError { get; set; }

        /// <summary>
        /// 尝试推送到hangfire中的次数
        /// </summary>
        public int PushHFCount { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public MPSendRequestTask()
        {
            this.CreateTime = DateTime.Now;
        }
    }
}
