using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 商场配置
    /// </summary>
    public class MallConfigRepo: MallSPBaseRepository_Mongo<MallConfig, long>
    {
        /// <summary>
        /// 获取积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Tuple<int, int>> GetBonusScalerV2(long mallId)
        {
            var config = await GetAsync(filterExp: x => x.MallID == mallId, includeFieldExp: x => new { x.ActivityBonusScaler, x.ActivityAmountScaler });
            if (config == null)
            {
                return new Tuple<int, int>(0, 0);
            }

            return new Tuple<int, int>(config.ActivityBonusScaler, config.ActivityAmountScaler); ;
        }

        /// <summary>
        /// 活动-积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="scaler"></param>
        /// <returns></returns>
        public async Task<bool> UpdateBonusScalerV2(long mallId, int scaler, int amount)
        {
            var query = Filter.Where(o => o.MallID == mallId);
            var update = Update.Set(o => o.ActivityBonusScaler, scaler).Set(x => x.ActivityAmountScaler, amount);

            await UpdateOneAsync(query, update);

            return true;
        }
    }
}
