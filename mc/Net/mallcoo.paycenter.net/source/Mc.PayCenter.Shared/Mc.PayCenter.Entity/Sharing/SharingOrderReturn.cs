using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{

    /// <summary>
    /// 分账回退表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingOrderReturn : IEntity<long>
    {
        public long ID { get; set; }

        /// <summary>
        /// 分账订单号
        /// </summary>
        public string SharingOrderId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 回单号ID，SR开头
        /// </summary>
        public string SharingOrderReturnId { get; set; }

        /// <summary>
        /// 回退渠道订单号
        /// </summary>
        public string SharingOrderReturnNo { get; set; }

        public string ReturnMchId { get; set; }

        public string ReturnMchNo { get; set; }

        public decimal ReturnAmount { get; set; }
        /// <summary>
        /// 回退描述
        /// </summary>
        public string Decription { get; set; }
        public long MallId { get; set; }

        public string Result { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
    }
}
