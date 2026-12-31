using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 拼团参与类型
    /// </summary>
    public enum JoinType
    {
        /// <summary>
        /// 未参团
        /// </summary>
        None=0,

        /// <summary>
        ///团长，拥有者
        /// </summary>
        Owner = 1,

        /// <summary>
        ///团员，参与者
        /// </summary>
        Member = 2,

        /// <summary>
        /// 机器人
        /// </summary>
        Robot=3
    }
}
