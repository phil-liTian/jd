namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 当前满足活动条件的消费传入参数
    /// </summary>
    public class GetMeetConditionByIBRIDParam : BaseParam
    {
        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && IBRID > 0 && UserID > 0;
    }
}