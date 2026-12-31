using Mc.Tuan.API.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 执行缓存数据
    /// </summary>
    public interface ITuanRateLimiterService
    {
        /// <summary>
        /// 执行缓存数据
        /// </summary>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        Task<DaemonsStartResult> CacheStockLimit();
    }
}
