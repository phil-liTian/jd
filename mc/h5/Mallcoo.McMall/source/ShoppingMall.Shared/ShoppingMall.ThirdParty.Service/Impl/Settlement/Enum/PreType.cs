using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Enum
{
    /// <summary>
    /// 清结算中心 PreType
    /// </summary>
    public enum PreType
    {
        /// <summary>
        /// 占用
        /// </summary>
        Occupy = 1,

        /// <summary>
        /// 占用返还
        /// </summary>
        Occupy_Back = 2,

        /// <summary>
        /// 使用
        /// </summary>
        Use = 3,

        /// <summary>
        /// 使用返还
        /// </summary>
        Use_Back = 4
    }
}
