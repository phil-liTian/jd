using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 子订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveOrderItem : IAutoIncr<long>
    {
        /// <summary>
        /// 子订单ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// 发放的券
        /// </summary>
        public List<SendCoupon> SendCouponList { get; set; }

        /// <summary>
        /// 发放的抽奖机会
        /// </summary>
        public List<SendLottery> SendLotteryList { get; set; }

        /// <summary>
        /// 发放的积分
        /// </summary>
        public SendScore SendScore { get; set; }
    }
}
