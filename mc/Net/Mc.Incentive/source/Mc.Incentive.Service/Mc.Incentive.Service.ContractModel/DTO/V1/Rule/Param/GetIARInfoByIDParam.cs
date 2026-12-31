namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    public class GetIARInfoByIDParam : BaseParam
    {
        /// <summary>
        /// 满赠详细规则ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 满赠基础规则主键ID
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
        public override bool IsValid() => base.IsValid() && IBRID > 0 && UserID > 0 && IARID > 0;

    }
}