using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    /// <summary>
    /// 积分清零DModel
    /// </summary>
    public class BonusClearDModel : BaseModel
    {
        /// <summary>
        /// 清零积分值
        /// </summary>
        public double ClearBonus { get; set; }
        /// <summary>
        /// 显示清零时间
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
