using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class BasicDictRepo : MallBase_OPLog_Repository_Mongo<BasicDict, long>
    {
        /// <summary>
        /// 获取
        /// </summary>
        /// <returns></returns>
        public async Task<BasicDict> Get(long id)
        {
            return await base.GetAsync(x => x.ID == id && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 获取 
        /// </summary>
        /// <returns></returns>
        public async Task<BasicDict> GetMaxByParentID(long pid)
        {
            return await base.GetAsync(x => x.ParentID == pid, null, x => x.ID, MongoDB.Repository.SortType.Descending,readPreference: MongoDB.Driver.ReadPreference.Primary);
        }

        /// <summary>
        /// 验证是否存在
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckExists(long id, string name)
        {
            return await base.ExistsAsync(x => (id == 0 || x.ID != id) && x.Name == name && x.Status == Enum.Status.Normal);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicDict>> GetListByPId(long pid)
        {
            return await base.GetListAsync(x => x.ParentID == pid && x.Status == Enum.Status.Normal, null, x => x.ID, MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<BasicDict>> GetListByPIds(List<long> pids)
        {
            return await base.GetListAsync(x => pids.Contains(x.ParentID) && x.Status == Enum.Status.Normal, null, x => x.ID, MongoDB.Repository.SortType.Ascending);
        }
    }
}
