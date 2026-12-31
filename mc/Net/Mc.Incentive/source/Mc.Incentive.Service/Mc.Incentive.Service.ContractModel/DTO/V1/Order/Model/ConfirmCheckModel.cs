namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 立即参与的基本参与要求验证返回实体
    /// </summary>
    public class ConfirmCheckModel
    {
        /// <summary>
        /// 用户当前可用积分
        /// </summary>
        public double UserBonus { get; set; }
    }
}