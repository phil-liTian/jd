using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 销控产品配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SaleManageProduct : IAutoIncr<long>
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
        /// 销控产品权重
        /// </summary>
        public int ProdWeight { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdName { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// 资金池平台ID(销控按量计费产品)
        /// </summary>
        public long CashPlatformID { get; set; }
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

        /// <summary>
        /// 初始化数据
        /// </summary>
        public SaleManageProduct()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
