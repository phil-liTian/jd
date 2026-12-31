using System;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    /// <summary>
    /// 查询清零积分返回
    /// </summary>
    public class CusQueryCleanupBonusModel
    {
        /// <summary>
        /// 清零积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 到期时间 （默认今年最后一天）
        /// </summary>
        public DateTime ExpireDate { get; set; }
        public string Desc { get; set; }
    }
}
