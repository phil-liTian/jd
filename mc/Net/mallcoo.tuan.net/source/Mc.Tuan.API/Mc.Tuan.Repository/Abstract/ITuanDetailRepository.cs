using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购说明仓储
    /// </summary>
    public interface ITuanDetailRepository
    {
        /// <summary>
        /// 查询团购
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<TuanDetail> GetTuanDetail(long id);

        Task<List<TuanDetail>> GetTuanDetailByIds(IEnumerable<long> ids);
    }
}
