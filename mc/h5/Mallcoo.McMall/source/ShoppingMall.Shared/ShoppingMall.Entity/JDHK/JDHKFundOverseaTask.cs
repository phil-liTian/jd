using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.JDHK
{
    /// <summary>
    /// 京东国际资金出境任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDHKFundOverseaTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string ExpressCompany { get; set; }

        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNo { get; set; }

        /// <summary>
        /// 任务是否成功（true：成功，false：待执行）
        /// </summary>
        public bool IsSuccess { get; set; }


        /// <summary>
        /// 资金出境单号
        /// </summary>
        public string FundOverseaOrderId { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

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
    }
}
