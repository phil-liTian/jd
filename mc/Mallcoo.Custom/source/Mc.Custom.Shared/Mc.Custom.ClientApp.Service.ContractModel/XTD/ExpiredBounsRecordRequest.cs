using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 即将清零积分记录查询
    /// </summary>
    public  class ExpiredBounsRecordRequest: BaseMallIdUIDRequest
    {
    }

    /// <summary>
    /// 即将清零积分记录
    /// </summary>
    public class UserExpiredBounsPlanModel 
    {
        /// <summary>
        /// 最近一次活动积分清零时间
        /// </summary>
        public DateTime? RecentActivityClearTime { get; set; }
        /// <summary>
        ///  最近一次活动积分清零积分
        /// </summary>
        public double RecentActivityBonus { get; set; }
        /// <summary>
        /// 年终清零时间
        /// </summary>
        public DateTime? YearEndClearTime { get; set; }
        /// <summary>
        /// 年终清零积分
        /// </summary>
        public double YearEndClearBonus { get; set; }
        /// <summary>
        /// 是否显示查看更多
        /// </summary>
        public bool IsShowMore { get; set; }
        /// <summary>
        /// 计划
        /// </summary>
        public List<ClientUser.Service.ContractModel.UserExpiredBounsPlan> Plans { get; set; }

    }
}
