using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    //
    // 摘要:
    //     每日可用时段
    public class DailyPartTime
    {
        //
        // 摘要:
        //     星期(存储：1 [代表周一]，2 [代表周二]...)
        public int Week { get; set; }
        //
        // 摘要:
        //     适用时段[开始]
        public TimeSpan TimeBegin { get; set; }
        //
        // 摘要:
        //     适用时段[结束]
        public TimeSpan TimeEnd { get; set; }
    }
}
