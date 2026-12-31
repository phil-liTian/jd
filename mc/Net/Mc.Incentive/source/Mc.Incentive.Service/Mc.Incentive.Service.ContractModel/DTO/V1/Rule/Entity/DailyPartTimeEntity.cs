using System;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 每日可用时段
    /// </summary>
    public class DailyPartTimeEntity
    {
        /// <summary>
        /// 适用时段[开始]
        /// </summary>
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束]
        /// </summary>
        public TimeSpan TimeEnd { get; set; }
    }
}