using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Enum.CM;
using Mc.Content.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Content.Entity.CM
{
    /// <summary>
    /// 消费信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ItemConsume 
    {
        /// <summary>
        /// 交易ID  
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 订单号   
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 商户ID   
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称   
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 金额     
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 消费时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 获得积分   
        /// </summary>
        public double Bonus { get; set; }

       

    }
}
