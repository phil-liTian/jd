using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity.Sharing
{
    /// <summary>
    /// 分账回退状态查询结果
    /// </summary>
    public class ShareOrderReturnStateQueryResult
    {
        /// <summary>
        /// 是否需要查询分账结果
        /// </summary>
        public bool NeedQuery { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
    }
}
