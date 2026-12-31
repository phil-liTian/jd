using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购日志仓储
    /// </summary>
    public interface ITuanLogRepository
    {
        /// <summary>
        /// 根据团购Id和版本查询日志
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="tuanVersion"></param>
        /// <returns></returns>
        Task<List<TuanOfferLog>> GetByIdAndVersionAsync(long tuanId, int tuanVersion);
    }
}
