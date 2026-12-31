using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 积分兑换规则仓储
    /// </summary>
    public class PointExchangeRulesRepository : CustomBaseRepository_Mongo<PointExchangeRules, string>
    {
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<PointExchangeRules> Get(long mallID)
        {
            var entity = await base.GetAsync(x => x.MallID == mallID);
            return entity;
        }

        public async Task<bool> UpdateDesc(long mallID, string desc, string updator, long updatorID)
        {
            return await base.FindOneAndUpdateAsync(Filter.Where(x => x.MallID == mallID),
                Builders<PointExchangeRules>.Update.Set(x => x.Description, desc).Set(x => x.Updator, updator).Set(x => x.UpdatorID, updatorID).Set(x => x.UpdateTime, DateTime.Now)) != null;
        }
    }
}
