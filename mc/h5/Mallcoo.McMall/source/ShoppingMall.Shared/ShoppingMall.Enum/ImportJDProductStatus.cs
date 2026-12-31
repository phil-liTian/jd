using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 导入状态
    /// </summary>
    public enum ImportJDProductStatus : int
    {
        /// <summary>
        /// 未创建
        /// </summary>
        None = 0,

        /// <summary>
        /// 已创建，未开始处理
        /// </summary>
        Created = 1,

        /// <summary>
        /// 处理中
        /// </summary>
        Processing = 2,

        /// <summary>
        /// 导入失败
        /// </summary>
        Failed = 3,

        /// <summary>
        /// 导入成功
        /// </summary>
        Completed = 4
    }
}
