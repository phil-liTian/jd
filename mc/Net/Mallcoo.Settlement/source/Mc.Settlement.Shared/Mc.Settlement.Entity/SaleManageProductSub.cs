using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 销控产品子项资金池配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SaleManageProductSub : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 销控产品ID
        /// </summary>
        public string ProdID { get; set; }
        /// <summary>
        /// 销控产品Code（作为服务商帐号MchNo）（对应资金池业务ID，CashBusinessID）
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdName { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdSubName { get; set; }
        /// <summary>
        /// 回调域名
        /// </summary>
        public string Domain { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        public SaleManageProductSub()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
