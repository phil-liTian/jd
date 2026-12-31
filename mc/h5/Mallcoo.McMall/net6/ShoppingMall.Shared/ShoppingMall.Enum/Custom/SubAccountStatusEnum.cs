using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分账状态
    /// </summary>
    public enum SubAccountStatusEnum
    {
        /// <summary>
        /// 创建
        /// </summary>
        Created=1,
        
        /// <summary>
        /// 成功
        /// </summary>
        Success=100,

        /// <summary>
        /// 失败
        /// </summary>
        Fail=200,
    }
}
