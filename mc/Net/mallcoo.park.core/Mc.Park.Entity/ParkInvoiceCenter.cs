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
    /// 发票中心
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkInvoiceCenter : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发票中心返回订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 订单ID 列表
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 订单编号 列表
        /// </summary>
        public List<string> OrderNos { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string BuisNo { get; set; }

        /// <summary>
        /// 发票金额(分)
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 是否开票成功
        /// </summary>
        public InvoiceStatesType InvoiceStatus { get; set; }

        /// <summary>
        /// 申请人 UUID
        /// </summary>
        public string ApplyUUID { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplicantID { get; set; }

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

        public ParkInvoiceCenter()
        {
            CreateTime = DateTime.Now;
            InvoiceStatus = InvoiceStatesType.Applying;
        }

    }
}
