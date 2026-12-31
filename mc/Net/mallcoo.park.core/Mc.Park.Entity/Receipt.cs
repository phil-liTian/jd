using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Park.Enum;


namespace Mc.Park.Entity
{
    /// <summary>
    /// 小票实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Receipt
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ReceiptID { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// 商店名称
        /// </summary>
        public string ShopName { get; set; }
        
        /// <summary>
        /// 消费金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 消费时间
        /// </summary>
        public DateTime ConsumeTime { get; set; }

        /// <summary>
        /// 核销状态，未核销=0，已核销=1
        /// </summary>
        public int CheckStatus { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime? CheckTime { get; set; }

        public Receipt()
        {
            Amount = 0;
            ConsumeTime = DateTime.Now;
            CheckStatus = 0;
        }
    }
}
