using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 每日可用时段
    /// </summary>
    public class DailyPartTime
    {
        /// <summary>
        /// 星期(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public int Week { get; set; }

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
