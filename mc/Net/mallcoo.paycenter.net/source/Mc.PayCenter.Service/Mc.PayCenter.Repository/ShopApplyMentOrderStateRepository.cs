using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IShopApplyMentOrderStateRepository))]
    public class ShopApplyMentOrderStateRepository : PayCenterBaseRepository<ShopApplyMentOrderState, string>, IShopApplyMentOrderStateRepository
    {
        /// <summary>
        /// 获取进件工单状态表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyMentOrderState>> GetByIds(List<string> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            return await GetListAsync(filter);
        }
    }
}
