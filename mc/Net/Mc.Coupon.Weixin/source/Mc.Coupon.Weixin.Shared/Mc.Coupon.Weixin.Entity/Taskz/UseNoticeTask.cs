using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Entity
{
    /// <summary>
    /// 券核销通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UseNoticeTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 微信券批次ID
        /// </summary>
        public string StockID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public string CouponID { get; set; }

        /// <summary>
        /// 请求入参
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 请求回参
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 任务是否执行成功（true：成功，false：没成功）
        /// 所有要通知的第三方都通知成功了，此处才是成功，否则是没成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 任务执行结果（每个第三方通知结果）
        /// </summary>
        public List<SuccessResult> SuccessResults { get; set; }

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
        /// 默认构造函数
        /// </summary>
        public UseNoticeTask()
        {
            Count = 0;
            IsSuccess = false;
            SuccessResults = new List<SuccessResult>();
            IsLock = false;
            CreateTime = DateTime.Now;
        }
    }


    public class SuccessResult
    {
        public NoticeType NoticeType;

        public bool NoticeResult;
    }


}
