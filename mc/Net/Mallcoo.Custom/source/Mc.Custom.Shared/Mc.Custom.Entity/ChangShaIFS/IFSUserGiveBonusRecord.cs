using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ChangShaIFS
{
    /// <summary>
    /// IFS积分赠送记录
    /// </summary>
    public class IFSUserGiveBonusRecord : LBaseMPEntity
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TradeDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleTitle { get; set; }
        /// <summary>
        /// 赠送积分值
        /// </summary>
        public decimal GiveBonus { get; set; }
        /// <summary>
        /// 赠送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime GiveTimeOfDay { get; set; }
        /// <summary>
        /// 赠送结果
        /// </summary>
        public bool Result { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string ErrMsg { get; set; }


    }
}
