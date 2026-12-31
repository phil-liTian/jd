using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{

    /// <summary>
    /// 退款 记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnOrderRecord : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShoppId { get; set; }
        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderId { get; set; }
        
        /// <summary>
        /// 支付中心退款单ID
        /// </summary>
        public string PayCenterRefundId { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string ReturnNo { get; set; }
        /// <summary>
        /// 分账回退业务单号 需要实时更新到主表上
        /// </summary>
        public string SharingReturnNo { get; set; }

        /// <summary>
        /// 补差回退业务单号
        /// </summary>
        public string SubsidyReturnNo { get; set; }

        /// <summary>
        /// 提交的接口数据
        /// </summary>
        public string ReqJson { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; } 

        public long CreatorId { get; set; }

        public string Creator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ReturnOrderRecordStatus Status { get; set; }

        /// <summary>
        /// 状态 
        /// </summary>

        public ReturnOrderRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            CreatorId = 0;
            Status = ReturnOrderRecordStatus.Refunding;
        }
    }
}
