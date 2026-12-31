using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Entity.WX
{
    [BsonIgnoreExtraElements]
    public class DownloadDetail : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 批次ID
        /// </summary>
        public string StockId { get; set; }
        /// <summary>
        /// 上传到oss后的地址
        /// </summary>
        public string OssUrl { get; set; }
        /// <summary>
        /// 下载任务类型
        /// </summary>
        public DownloadTaskType TaskType { get; set; }
        /// <summary>
        /// 下载任务状态
        /// </summary>
        public DownloadTaskStatus TaskStatus { get; set; }
        /// <summary>
        /// 下载数据处理状态
        /// </summary>
        public DownloadDataStatus DataStatus { get; set; }
        /// <summary>
        /// 下载完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime DownLoadTime { get; set; }
        /// <summary>
        /// 尝试下载次数
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 下载出错时的信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 总数据条数
        /// </summary>
        public long TotalCount { get; set; }
        /// <summary>
        /// 相关券的数量
        /// </summary>
        public long CouponCount { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public DownloadDetail()
        {
            CreateTime = DateTime.Now;
        }
    }
}
