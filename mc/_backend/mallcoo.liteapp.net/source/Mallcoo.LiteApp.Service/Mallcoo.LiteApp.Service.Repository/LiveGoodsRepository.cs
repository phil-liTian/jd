using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(LiveGoodsRepository))]
    /// <summary>
    /// 直播商品管理
    /// </summary>
    public class LiveGoodsRepository : LiteAppBaseRepository_Mongo<LiveGoods, long>
    {
        public async Task AddLiveGoods(LiveGoods goods)
        {
            await InsertAsync(goods);
        }

        public async Task<LiveGoods> GetByAuditIdGoodsId(string appId, long goodsId)
        {
            var filter = Filter.Eq(nameof(LiveInfo.IsDel), false) & Filter.Eq(nameof(LiveGoods.GoodsId), goodsId) &  Filter.Eq(nameof(LiveGoods.AppId), appId);
            var liveGodds = await this.GetAsync(filter);
            return liveGodds;
        }

        public async Task UpdateAuditStatus(LiveGoods goods)
        {
            var filter = Filter.Eq(nameof(LiveGoods.ID), goods.ID);
            var update = Update.Set(nameof(LiveGoods.AuditStatus), goods.AuditStatus)
                .Set(nameof(LiveGoods.LastUpdateTime), DateTime.Now)
                .Set(nameof(LiveGoods.Updator), goods.Updator);
            if(goods.AuditId !=0)
            {
                update = update.Set(nameof(LiveGoods.AuditId), goods.AuditId);
            }
            await this.UpdateOneAsync(filter, update);
        }

        public async Task UpdateLiveGoodsData(LiveGoods goods)
        {
            var filter = Filter.Eq(nameof(LiveGoods.ID), goods.ID);
            var update = Update.Set(nameof(LiveGoods.LastUpdateTime), DateTime.Now)
            .Set(nameof(LiveGoods.Updator), goods.Updator);
            //不空才去修改内容
            if (!string.IsNullOrEmpty(goods.CoverImageFileUrl))
            {
                update = update.Set(nameof(LiveGoods.CoverImageFileUrl), goods.CoverImageFileUrl);
            }
            if (!string.IsNullOrEmpty(goods.CoverImgMediaId))
            {
                update = update.Set(nameof(LiveGoods.CoverImgMediaId), goods.CoverImgMediaId);
            }
            if (!string.IsNullOrEmpty(goods.CoverImgUrl))
            {
                update = update.Set(nameof(LiveGoods.CoverImgUrl), goods.CoverImgUrl);
            }
            if (!string.IsNullOrEmpty(goods.Name))
            {
                update = update.Set(nameof(LiveGoods.Name), goods.Name);
            }
            if (!string.IsNullOrEmpty(goods.Url))
            {
                update = update.Set(nameof(LiveGoods.Url), goods.Url);
            }
            if (goods.PriceType != 0)
            {
                update = update.Set(nameof(LiveGoods.PriceType), goods.PriceType);
            }
            if (goods.Price != 0)
            {
                update = update.Set(nameof(LiveGoods.Price), goods.Price);
            }
            if (goods.Price2 != 0)
            {
                update = update.Set(nameof(LiveGoods.Price2), goods.Price2);
            }
            await this.UpdateOneAsync(filter, update);
        }

        public async Task DeleteGoods(string appId, long goodsId)
        {
            var filter = Filter.Eq(nameof(LiveGoods.AppId), appId) & Filter.Eq(nameof(LiveGoods.GoodsId), goodsId);
            await  FindOneAndDeleteAsync(filter);
        }

    }
}
