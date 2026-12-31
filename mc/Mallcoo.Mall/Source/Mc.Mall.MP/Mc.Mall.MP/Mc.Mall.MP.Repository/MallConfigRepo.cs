using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class MallConfigRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.MallConfig, long>
    {

        /// <summary>
        /// 活动-积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="scaler"></param>
        /// <returns></returns>
        public async Task<bool> UpdateBonusScaler(long mallId,int scaler)
        {
            var query = Filter.Where(o=>o.MallID==mallId);
            var update = Update.Set(o=>o.ActivityBonusScaler,scaler);

            await UpdateOneAsync(query,update);

            return true;
        }
        /// <summary>
        /// 活动-积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="scaler"></param>
        /// <returns></returns>
        public async Task<bool> UpdateBonusScalerV2(long mallId, int scaler,int amount)
        {
            var query = Filter.Where(o => o.MallID == mallId);
            var update = Update.Set(o => o.ActivityBonusScaler, scaler).Set(x => x.ActivityAmountScaler,amount);

            await UpdateOneAsync(query, update);

            return true;
        }

        /// <summary>
        /// 获取积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<int> GetBonusScaler(long mallId)
        {
            var config=await GetAsync(filterExp:x=>x.MallID==mallId,includeFieldExp: x=>new { x.ActivityBonusScaler });
            if (config == null)
            {
                return 0;
            }

            return config.ActivityBonusScaler;
        }

        /// <summary>
        /// 获取积分换算比例配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Tuple<int,int>> GetBonusScalerV2(long mallId)
        {
            var config = await GetAsync(filterExp: x => x.MallID == mallId, includeFieldExp: x => new { x.ActivityBonusScaler,x.ActivityAmountScaler });
            if (config == null)
            {
                return new Tuple<int, int>(0,0);
            }

            return new Tuple<int, int>(config.ActivityBonusScaler, config.ActivityAmountScaler); ;
        }

        public async Task ModifyMallConfig(MallConfig entity)
        {
            //await mallConfigRepo.FindOneAndUpdateAsync(x => x.ID == mallconfig.ID, u => u.Set(x => x.ShopCollateList, datalist), mallconfig.MallID, Identity.CMSUser.ID, Identity.CMSUser.Name);
            var filter = Filter.Eq(nameof(MallConfig.ID), entity.ID);
            var update = Update.Set(nameof(MallConfig.IsBranWallEnable), entity.IsBranWallEnable)
                               .Set(nameof(MallConfig.BranWallPhoto), entity.BranWallPhoto)
                               .Set(nameof(MallConfig.RecommendShopList), entity.RecommendShopList)
                               .Set(nameof(MallConfig.ShopListDisplayType), entity.ShopListDisplayType)
                               .Set(nameof(MallConfig.ShopCollateList), entity.ShopCollateList)
                               .Set(nameof(MallConfig.UpdatorID), entity.UpdatorID)
                               .Set(nameof(MallConfig.Updator), entity.Updator);

            await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }



    }
}
