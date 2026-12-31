using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 直播商品数据
    /// </summary>
    [DependencyIoc(typeof(LiveGoodsRepository))]
    public class LiveGoodsRepository : LiteAppBaseRepository_Mongo<LiveGoods, long>
    {
        public async Task<List<LiveGoods>> GetAllGoodsByAppId(string appId)
        {
            var filter = Filter.Eq(nameof(LiveGoods.AppId), appId);
            return await base.GetListAsync(filter);
        }

        public async Task<LiveGoods> GetByAppIdGoodsId(string appId, long goodsId)
        {
            var filter = Filter.Eq(nameof(LiveInfo.IsDel), false) & Filter.Eq(nameof(LiveGoods.GoodsId), goodsId) & Filter.Eq(nameof(LiveGoods.AppId), appId);
            var liveGodds = await this.GetAsync(filter);
            return liveGodds;
        }


        /// <summary>
        /// 修改直播商品状态信息
        /// </summary>
        /// <returns></returns>
        public async Task UpdateLiveGoods(LiveGoods entity)
        {
            var filter = Filter.Eq(nameof(LiveGoods.ID), entity.ID);
            var update = Update.Set(nameof(LiveGoods.CoverImgUrl), entity.CoverImgUrl)
                .Set(nameof(LiveGoods.Name), entity.Name)
                .Set(nameof(LiveGoods.Url), entity.Url)
                  .Set(nameof(LiveGoods.System), entity.System)
                .Set(nameof(LiveGoods.BussinessId), entity.BussinessId)
                .Set(nameof(LiveGoods.PriceType), entity.PriceType)
                .Set(nameof(LiveGoods.Price), entity.Price)
                .Set(nameof(LiveGoods.Price2), entity.Price2)
                .Set(nameof(LiveGoods.AuditStatus), entity.AuditStatus)
                .Set(nameof(LiveGoods.ThirdPartyTag), entity.ThirdPartyTag)
                .Set(nameof(LiveGoods.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取所有AppId列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetAllAppId()
        {
            var filter = Filter.Eq(nameof(LiveGoods.IsDel), false);
            return await base.DistinctAsync(x => x.AppId, filter);
        }
    }
}
