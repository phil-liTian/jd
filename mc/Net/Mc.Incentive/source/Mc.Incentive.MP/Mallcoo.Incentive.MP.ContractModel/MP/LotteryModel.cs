using Mc.Incentive.Enum.Other;
using Mc.Lottery.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.MP.ContractModel
{
    /// <summary>
    /// 返回抽奖列表拼接实体
    /// </summary>
    public class LotteryModel
    {
        /// <summary>
        /// 抽奖编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string LotteryName { get; set; }

        /// <summary>
        /// 抽奖类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 抽奖类型
        /// </summary>
        public LotteryType LotteryType { get; set; }

        /// <summary>
        /// 抽奖版本
        /// </summary>
        public LotteryVersionType Version { get; set; }

        /// <summary>
        /// 抽奖Url（C端查看详情）
        /// </summary>
        public string LotteryUrl { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string DisplayTimeBegin { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string DisplayTimeEnd { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 赠送机会
        /// </summary>
        public int SendCount { get; set; }

    }
}
