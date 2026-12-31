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
    /// 报名发券记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActSignSendCouponRecord : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 报名记录ID
        /// </summary>
        public long SignID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///  是否授权【默认未授权】
        /// </summary>
        public bool IsEmpower { get; set; }
        /// <summary>
        ///  授权值
        /// </summary>
        public string AuthApplyID { get; set; }
        /// <summary>
        /// 任务状态【1、成功；2、失败；】
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TaskCreateTime { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
