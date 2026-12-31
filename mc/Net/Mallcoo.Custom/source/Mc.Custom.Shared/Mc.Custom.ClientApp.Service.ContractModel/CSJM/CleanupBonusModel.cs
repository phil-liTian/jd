namespace Mc.Custom.ClientApp.Service.ContractModel.CSJM
{
    /// <summary>
    /// 
    /// </summary>
    public class CleanupBonusModel
    {
        /// <summary>
        /// 清零积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 到期时间 （默认今年最后一天）
        /// </summary>
        public string ExpireDate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Other { get; set; }
    }
}
