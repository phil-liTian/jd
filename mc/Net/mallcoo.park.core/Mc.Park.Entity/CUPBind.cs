using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 银联支付车主平台
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CUPBind : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 授权状态
        /// </summary>
        public CUPBindStatus Status { get; set; }

        /// <summary>
        /// 银联返回的订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 银联返回的签约号
        /// </summary>
        public string SignId { get; set; }

        /// <summary>
        /// 签约时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间，也可以叫解绑时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public CUPBind()
        {
            MallID = 0;
            UID = 0;
            Status = CUPBindStatus.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
