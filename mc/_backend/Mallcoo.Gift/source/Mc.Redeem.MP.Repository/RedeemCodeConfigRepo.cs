using Mc.Redeem.BaseRepository.Mongo;
using Mc.Redeem.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Redeem.MP.Repository
{
    public class RedeemCodeConfigRepo : RedeemBaseRepository_Mongo<RedeemConfig, long>
    {
        /// <summary>
        /// 兑换码基础配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RedeemConfig> GetRedeemCodeConfig(long mallID)
        {
            var filter = Filter.Where(c => c.MallID == mallID);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateConfig(long id,UpdateDefinition<RedeemConfig> update) {

            return (await FindOneAndUpdateAsync(x => x.ID == id, update))!=null;
        }
    }
}
