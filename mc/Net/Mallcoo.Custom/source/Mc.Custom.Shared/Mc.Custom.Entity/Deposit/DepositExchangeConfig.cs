using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    /// <summary>
    /// 储值卡 积分兑换 配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DepositExchangeConfig : LBaseMPEntity
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }


        /// <summary>
        /// 兑换比例 (eg:1积分=5元)
        /// </summary>
        [BsonIgnore]
        public decimal BonusExchange { get; set; }

        /// <summary>
        /// 兑换比例 积分兑换
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 兑换比例 金额兑换
        /// </summary>
        public int Amount { get; set; }


        /// <summary>
        /// 兑换规则说明
        /// </summary>
        public string BonusExchangeDes { get; set; }
        /// <summary>
        /// 生效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 生效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }


    }
}
