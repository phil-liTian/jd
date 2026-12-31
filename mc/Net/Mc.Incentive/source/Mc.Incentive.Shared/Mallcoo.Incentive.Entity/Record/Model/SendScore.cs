using Mc.Incentive.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 发积分记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SendScore
    {
        /// <summary>
        /// 积分编号（加减积分必须要单号标识，ScoreNumber=IncentiveOrder.OrderNumber + "_" + 增长序列号）
        /// </summary>
        public string ScoreNumber { get; set; }

        /// <summary>
        /// 赠送积分的数量
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 发放积分状态
        /// </summary>
        public SendStateType SendState { get; set; }

        /// <summary>
        /// 发放积分描述
        /// </summary>
        public string SendMsg { get; set; }

        /// <summary>
        /// 发放积分时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 退积分状态
        /// </summary>
        public ReturnStateType ReturnState { get; set; }

        /// <summary>
        /// 退积分描述
        /// </summary>
        public string ReturnMsg { get; set; }

        /// <summary>
        /// 退积分时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReturnTime { get; set; }
    }
}
