using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 积分明细
    /// </summary>
    public class BonusHistoryResponse
    {
        /// <summary>
        /// 积分明细列表
        /// </summary>
        public List<BonusHistorySModel> BonusHistorySModelList { get; set; }

        /// <summary>
        /// 用户当前总积分
        /// </summary>
        public double TotalBonus { get; set; }
    }

    public class BonusHistorySModel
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
