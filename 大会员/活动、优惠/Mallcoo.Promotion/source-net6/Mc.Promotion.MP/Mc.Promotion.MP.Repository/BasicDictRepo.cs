using MallCoo.Framework.MongoDB;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    public class BasicDictRepo : MallBase_OPLogRepo<BasicDict, long>
    {
        /// <summary>
        /// 获取 
        /// </summary>
        /// <returns></returns>
        public async Task<BasicDict> GetMaxByParentID(long pid)
        {
            var filter = Filter.Eq(x => x.ParentID,pid);
            var sort = Sort.Descending(x => x.ID);
            return await base.GetAsync(filter, sort: sort, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 验证是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckExists(long id, string name)
        {
            return await base.ExistsAsync(x => (id == 0 || x.ID != id) && x.Name == name && x.Status == Mc.Mall.Enum.Status.Normal);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicDict>> GetListByPId(long pid)
        {
            return await base.GetListAsync(x => x.ParentID == pid && x.Status == Mc.Mall.Enum.Status.Normal, null, x => x.ID, SortType.Ascending);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicDict>> GetListByPIds(List<long> pids)
        {
            return await base.GetListAsync(x => pids.Contains(x.ParentID) && x.Status == Mc.Mall.Enum.Status.Normal, null, x => x.ID, SortType.Ascending);
        }
    }
}
