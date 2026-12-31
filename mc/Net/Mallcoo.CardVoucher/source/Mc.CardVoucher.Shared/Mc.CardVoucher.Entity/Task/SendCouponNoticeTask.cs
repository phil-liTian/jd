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
    /// 领券通知 任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendCouponNoticeTask : IEntity<string>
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
        /// 操作渠道
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 卡券ID集合
        /// 一条用单券发放配置，多条用多券发放配置
        /// </summary>
        public List<long> CVIList { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 是否已处理（true：已处理）
        /// </summary>
        public bool IsProcess { get; set; }
        
        /// <summary>
        /// 请求描述
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 响应描述
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 是否已被锁住
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 被锁住的时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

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
        /// 
        /// </summary>
        public SendCouponNoticeTask()
        {
            ExecuteCount = 0;
            IsProcess = false;
            IsLock = false;
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
        }
    }
}
