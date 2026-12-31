using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Entity.Discount;
using Mc.Custom.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ChangShaIFS
{
    /// <summary>
    /// 
    /// </summary>
    public class IFSShopConsumeBonusRule : LBaseMPEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public IFSShopConsumeBonusRule()
        {
            IsDel = false;
        }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleTitle { get; set; }
        /// <summary>
        /// 商户信息
        /// </summary>
        public List<ShopInfo> Shops { get; set; }
        /// <summary>
        /// 积分倍率
        /// </summary>
        public decimal BonusMagnification { get; set; }
        /// <summary>
        /// 消费门槛金额
        /// </summary>
        public decimal AmountThreshold { get; set; }
        /// <summary>
        /// 消费封顶金额
        /// </summary>
        public decimal AmountUpperLimit { get; set; }
        /// <summary>
        /// 赠送积分上限
        /// </summary>
        public decimal BonusUpperLimit { get; set; }
        /// <summary>
        /// 单日最大赠送次数
        /// </summary>
        public int Frequency { get; set; }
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
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

    }
}
