using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 消费小票信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SmallTicket
    {
        /// <summary>
        /// 内部交易流水ID（SP_UserCenter.ConsBonusHistory._id）
        /// </summary>
        public long InnerID { get; set; }

        /// <summary>
        /// 内部交易流水号（SP_UserCenter.ConsBonusHistory.TradeID）
        /// </summary>
        public string InnerSerialID { get; set; }

        /// <summary>
        /// 外部交易流水号（SP_UserCenter.ConsBonusHistory.TradeSerialNo）
        /// </summary>
        public string OuterSerialID { get; set; }

        /// <summary>
        ///业态ID（SP_UserCenter.ConsBonusHistory.CommercialTypeID）
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称（SP_UserCenter.ConsBonusHistory.CommercialTypeName）
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 消费商户ID（SP_UserCenter.ConsBonusHistory.ShopID）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 消费商户名称（SP_UserCenter.ConsBonusHistory.ShopName）
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 消费金额（SP_UserCenter.ConsBonusHistory.RealAmount）
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 消费积分（SP_UserCenter.ConsBonusHistory.RealBonus）
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 交易时间（SP_UserCenter.ConsBonusHistory.TradeTime）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeTime { get; set; }
    }
}
