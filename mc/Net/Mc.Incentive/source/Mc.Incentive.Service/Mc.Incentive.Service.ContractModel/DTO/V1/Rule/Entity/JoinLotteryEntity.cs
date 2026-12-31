using Mc.Incentive.Enum.Other;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与的抽奖
    /// </summary>
    public class JoinLotteryEntity
    {
        /// <summary>
        /// 抽奖ID(Lottery.BasicInformation._id)
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 抽奖名称(Lottery.BasicInformation.Name)
        /// </summary>
        public string Name { get; set; }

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
        /// 赠送的抽奖机会数量
        /// </summary>
        public int SendCount { get; set; }
    }
}