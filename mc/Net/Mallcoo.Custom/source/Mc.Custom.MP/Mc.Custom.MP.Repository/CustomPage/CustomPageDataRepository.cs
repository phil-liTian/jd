using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomPage;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CustomPage
{
    public class CustomPageDataRepository : MLong_CustomRepostory<CustomPageData>
    {
        public async Task Save(CustomPageData entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Name == entity.Name);
            if (await ExistsAsync(filter))
            {
                await UpdateOneAsync(filter, update: Update.Set(o => o.Data, entity.Data).Set(o => o.UpdatorID, entity.CreatorID).Set(o => o.Updator, entity.Updator).Set(o => o.UpdateTime, DateTime.Now));
            }
            else
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
        }
    }
}
