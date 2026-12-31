using Mc.Mall.Enum;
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
    /// 优惠领取详细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionUserReceiveDetail : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 优惠领取任务表ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 优惠名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 优惠图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public PromotionExecuteStatus ReceiveStatus { get; set; }

        /// <summary>
        /// 优惠领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 优惠发放时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrMess { get; set; }

        /// <summary>
        ///  无参构造
        /// </summary>
        public PromotionUserReceiveDetail()
        {
            ReceiveTime = DateTime.Now;
        }
    }
}
