using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 关联商户相关能力
    /// </summary>
    public interface IRelateProvider
    {
        /// <summary>
        /// 提交关联申请
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="mallId"></param>
        /// <param name="relateChannel"></param>
        /// <returns></returns>
        Task<ChannelRspResult> SubmitRelateApply(long accountId, long mallId, ApplyCategories relateChannel);
    }
}
