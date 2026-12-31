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
    /// 活动商场限制
    /// </summary>
    public class MallActivityLimitRepo : MallSPBaseRepository_Mongo<MallActivityLimit, long>
    {
        /// <summary>
        /// 获取限制
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetMallIDList()
        {
            var filter = Filter.Empty;

            var list = await base.GetListAsync(filter);
            if(list != null && list.Count > 0)
            {
                var entity = list.FirstOrDefault();
                if(entity != null)
                {
                    return entity.MallIDList;
                }
            }
            return new List<long>();
        }
    }
}
