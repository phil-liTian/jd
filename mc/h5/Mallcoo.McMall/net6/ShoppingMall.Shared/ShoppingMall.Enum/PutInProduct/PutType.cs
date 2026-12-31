using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.PutInProduct
{

    /// <summary>
    /// 投放类型
    /// </summary>
    public enum PutTypeEnum
    {
        /// <summary>
        /// 无效
        /// </summary>
        None=0,
        /// <summary>
        /// 秒杀
        /// </summary>
        Seckill=1,

        /// <summary>
        /// 拼团
        /// </summary>
        Group=2

    }
}
