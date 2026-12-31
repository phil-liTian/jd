using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 主页菜单
    /// </summary>
    public class IndexMenuRepo : MallSPBaseRepository_Mongo<IndexMenu, long>
    {
        /// <summary>
        /// 根据商场ID获取主页菜单
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexMenu> GetByMallID(long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexMenu.MallID), mallID), Filter.Eq(nameof(IndexMenu.Status), Status.Normal));
            return await base.GetAsync(filter,null, Sort.Descending(x => x.ID));
        }

        /// <summary>
        /// 根据商场ID获取主页菜单List
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<IndexMenu>> GetListByMallID(long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexMenu.MallID), mallID), Filter.Eq(nameof(IndexMenu.Status), Status.Normal));
            return await base.GetListAsync(filter, null, Sort.Descending(x => x.ID));
        }
    }
}
