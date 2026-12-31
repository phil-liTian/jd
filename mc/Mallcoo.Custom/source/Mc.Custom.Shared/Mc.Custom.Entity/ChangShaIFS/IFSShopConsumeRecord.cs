using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ChangShaIFS
{
    /// <summary>
    /// IFS消费记录
    /// </summary>
    public class IFSShopConsumeRecord : LBaseMPEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 获得基础积分
        /// </summary>
        public double BasicConsumeBonus { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeDateTime { get; set; }
        /// <summary>
        /// 交易时间 yyyy-MM-dd
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeDate { get; set; }
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; } = 0;
    }
}
