using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 主页头
    /// </summary>
    public class IndexHeadRepo : MallSPBaseRepository_Mongo<IndexHead, long>
    {
        /// <summary>
        /// 获取指定商场的头
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexHead> GetByMallID(long mallID)
        {
            var filter = Filter.And(Filter.Where(x => x.MallID == mallID && x.Status == Enum.Status.Normal));
            return await base.GetAsync(filter);
        }
    }
}
