using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Point
{
    /// <summary>
    /// 积分抵现记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PointDeductionRecord : LIDEntity
    {
        /// <summary>
        /// 消费单号
        /// </summary>
        [SubDisplayName("消费单号", 8)]
        public string ConsumeOrderNo { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 店铺名称
        /// </summary>
        [SubDisplayName("店铺", 7)]
        public string ShopName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        [SubDisplayName("昵称", 6)]
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 5)]
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        [SubDisplayName("会员卡号", 3)]
        public string CardNo { get; set; }
        /// <summary>
        /// 会员卡等级ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        [SubDisplayName("会员等级", 4)]
        public string MallCardTitle { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 抵扣规则ID
        /// </summary>
        [SubDisplayName("规则ID", 0)]
        public long RuleID { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        [SubDisplayName("消费单金额", 9)]
        public double Amount { get; set; }
        /// <summary>
        /// 消耗积分
        /// </summary>
        [SubDisplayName("抵扣积分", 11)]
        public double UseBonus { get; set; }
        /// <summary>
        /// 抵扣金额
        /// </summary>
        [SubDisplayName("抵扣金额", 10)]
        public double DeductionAmount { get; set; }
        /// <summary>
        /// 是否已退单
        /// </summary>
        public bool IsReturn { get; set; }
        /// <summary>
        /// 退单号
        /// </summary>
        public string ReturnOrderNo { get; set; }
        /// <summary>
        /// 积分调整单号
        /// </summary>
        public string BonusOrderNo { get; set; }
        /// <summary>
        /// 退单号
        /// </summary>
        public string ReturnBonusOrderNo { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [SubDisplayName("抵扣时间", 2)]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 记录更新时间 - 目前只会在退回时更新
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    public class PointDeductionRecordExport : PointDeductionRecord
    {
        /// <summary>
        /// 规则名称
        /// </summary>
        [SubDisplayName("规则名称", 1)]
        public string RuleName { get; set; }

        /// <summary>
        /// 抵扣状态
        /// </summary>
        [SubDisplayName("抵扣状态", 12)]
        public string DeductionStatus
        {
            get
            {
                if (IsReturn)
                {
                    return "已退单";
                }
                return "抵扣成功";
            }
        }
    }
}
