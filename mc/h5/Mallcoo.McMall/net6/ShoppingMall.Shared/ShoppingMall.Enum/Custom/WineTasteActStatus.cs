using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 品鉴活动状态
    /// </summary>
    public enum WineTasteActStatus
    {
        /// <summary>
        /// 创建
        /// </summary>
        SetUp=1,

        /// <summary>
        /// 已创建
        /// </summary>
        Created=2,

        /// <summary>
        /// 删除
        /// </summary>
        Delete=99
    }
}
