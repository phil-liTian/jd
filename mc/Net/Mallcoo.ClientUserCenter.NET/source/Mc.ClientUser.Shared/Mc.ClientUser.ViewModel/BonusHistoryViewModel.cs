using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// 积分变更记录Model
    /// </summary>
    public class BonusHistoryViewModel
    {
        /// <summary>
        /// 积分时间
        /// </summary>
        public string BonusTime { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 变动描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 积分类型
        /// </summary>
        public string BonusType { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }
}
