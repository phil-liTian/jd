using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.ContractModel.DTO.Order
{
    /// <summary>
    /// 小票信息DTO
    /// </summary>
    public class SmallTicketEntity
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
        /// 消费商户ID（SP_UserCenter.ConsBonusHistory.ShopID）
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 消费金额（SP_UserCenter.ConsBonusHistory.RealAmount）
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 消费积分（SP_UserCenter.ConsBonusHistory.RealBonus）
        /// </summary>
        public double Bonus { get; set; }
    }
}
