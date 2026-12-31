using Mc.Incentive.Enum;
using Mc.Incentive.Enum.Other;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 参与的抽奖
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinLottery
    {
        /// <summary>
        /// 抽奖ID(Lottery.BasicInformation._id)
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 活动类型（新版抽奖使用）
        /// </summary>
        public int LotteryType { get; set; }

        /// <summary>
        /// 抽奖版本（新版抽奖使用）
        /// </summary>
        public LotteryVersionType Version { get; set; }

        /// <summary>
        /// 抽奖Url（C端查看详情）
        /// </summary>
        public string LotteryUrl { get; set; }

        /// <summary>
        /// 抽奖名称(Lottery.BasicInformation.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 赠送的抽奖机会数量
        /// </summary>
        public int SendCount { get; set; }

    }
}
