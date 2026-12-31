using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.Entity
{

    [BsonIgnoreExtraElements]
    public  class ExchangeStatisticsByDay : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 兑换天
        /// yyyyMMss
        /// </summary>
        public long  ExchangeData { get; set; }

        /// <summary>
        /// 一天内
        /// </summary>
        public int Count { get; set; }
    }
}
