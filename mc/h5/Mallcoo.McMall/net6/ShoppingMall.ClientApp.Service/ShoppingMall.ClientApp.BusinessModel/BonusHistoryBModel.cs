using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 用户积分明细
    /// </summary>
    public class BonusHistoryBModel
    {
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime BonusTime { get; set; }

        /// <summary>
        /// 积分类型
        /// </summary>
        public string BonusType { get; set; }
    }
}
