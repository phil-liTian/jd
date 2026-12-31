using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 交易曲线图 数据搜索类型
    /// </summary>
   public  enum CurveDateType
    {
        /// <summary>
        /// 近1 月
        /// </summary>
        OneMouth=1,

        /// <summary>
        /// 近3月
        /// </summary>
        ThreeMouth=2,

        /// <summary>
        /// 近6月
        /// </summary>
        SixMouth=3,

        /// <summary>
        /// 近1年
        /// </summary>
        OneYear=4,

        /// <summary>
        /// 近3年
        /// </summary>
        ThreeYear=5,
    }
}
