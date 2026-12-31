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
    /// <summary>
    /// 支付账号扩展信息仓储
    /// </summary>
    [DependencyIoc(typeof(IPayAccountConfigExtRepository))]
    public class PayAccountConfigExtRepository : PayCenterBaseRepository<PayAccountConfigExt, string>,IPayAccountConfigExtRepository
    {
        public async Task changeCmbNewPubKey(PayAccountConfigExt configExt)
        {
            var filter = Filter.Eq(nameof(PayAccountConfigExt.ID), configExt.ID);
            await this.UpdateOneAsync(filter, configExt,true);
        }
        /// <summary>
        /// 根据ids获取支付账号扩展信息列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<PayAccountConfigExt>> GetExtByIds(List<string> ids)
        {
            var filter = Filter.Where(l=>ids.Contains(l.ID));
            return await base.GetListAsync(filter);
        }

    }
}
