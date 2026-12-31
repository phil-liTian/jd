namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 参与的抽奖
    /// </summary>
    public class JoinCardTypeEntity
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
        /// 赠送的抽奖机会数量
        /// </summary>
        public int SendCount { get; set; }
    }
}