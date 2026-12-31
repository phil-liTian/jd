namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 满赠详情基础信息传入参数
    /// </summary>
    public class GetIncentiveBaseInfoByIDParam : BaseParam
    {
        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }
        
        /// <summary>
        /// 验证参数（true：满足参数验证）
        /// </summary>
        /// <returns></returns>
        public override bool IsValid() => base.IsValid() && IBRID > 0;
    }
}