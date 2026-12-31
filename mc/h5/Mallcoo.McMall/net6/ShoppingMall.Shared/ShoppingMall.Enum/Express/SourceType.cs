using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Express
{
    /// <summary>
    /// 物流数据来源
    /// </summary>
    public enum SourceType
    {
        /// <summary>
        /// 电商
        /// </summary>
        Shopping=1,

        /// <summary>
        /// 抽奖平台
        /// </summary>
        Lottery=10,

        /// <summary>
        /// 酒窖发货
        /// </summary>
        WineCellar=20,

    }
}
