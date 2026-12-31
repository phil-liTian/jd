using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Content.Entity.Ads;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository.Ads
{
    /// <summary>
    /// 浮标广告
    /// </summary>
    public class AdsBuoyRepo : ContentBaseRepository_Mongo<AdsBuoy, long>
    {
        public async Task<AdsBuoy> ModifyAdsBuoy(AdsBuoy entity)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, entity.ID),
                                Filter.Eq(x => x.MallID,entity.MallID)
                );
            var update = Update.Set(x => x.IsShow, entity.IsShow)
                               .Set(x => x.ShowLocation, entity.ShowLocation)
                               .Set(x => x.ShowEnvironment, entity.ShowEnvironment)
                               .Set(x => x.Photo, entity.Photo)
                               .Set(x => x.SysfunctionResID, entity.SysfunctionResID)
                               .Set(x => x.UpdateTime,DateTime.Now)
                               .Set(x => x.Updator, entity.Updator)
                               .Set(x => x.UpdatorID, entity.UpdatorID)
                ;
            return await base.FindOneAndUpdateAsync(filter, update);
        }
    }
}
