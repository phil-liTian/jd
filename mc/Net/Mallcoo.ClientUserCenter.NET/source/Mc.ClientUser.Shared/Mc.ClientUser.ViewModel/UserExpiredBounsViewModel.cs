
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
   public class UserExpiredBounsViewModel
    {
        /// <summary>
        /// 积分清零积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分到期时间（显示清零时间）
        /// </summary>
        public DateTime ClearTime { get; set; }
        /// <summary>
        /// 实际清零时间
        /// </summary>
        public DateTime RealClearTime { get; set; }
        /// <summary>
        /// 清零详情
        /// </summary>
        public List<ExpiredBounsDetail> ExpiredBounsDetails { get; set; }
    }

    /// <summary>
    /// 清零详情
    /// </summary>
    public class ExpiredBounsDetail
    {
        /// <summary>
        /// 清零时间
        /// </summary>
        public DateTime ClearTime { get; set; }

        /// <summary>
        /// 清零积分
        /// </summary>
        public double Bonus { get; set; }
    }
}
