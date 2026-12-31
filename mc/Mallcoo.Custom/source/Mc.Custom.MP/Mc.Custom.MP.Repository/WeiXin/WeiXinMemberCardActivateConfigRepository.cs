using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.WeiXin;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class WeiXinMemberCardActivateConfigRepository : CustomBaseRepository_Mongo<WeiXinMemberCardActivateConfig, long>
    {
        public async Task UpdateOne(Mc.Custom.Entity.WeiXin.WeiXinMemberCardActivateConfig model)
        {
            var filter = Filter.Where(o => o.MallID == model.MallID);
            if (await ExistsAsync(filter))
            {
                model.UpdateTime = DateTime.Now;
                model.UpdatorID = model.UpdatorID;
                model.Updator = model.Updator;
                var updater = Update
                    .Set(o => o.required_form, model.required_form)
                    .Set(o => o.optional_form, model.optional_form)
                    .Set(o => o.UpdatorID, model.UpdatorID)
                    .Set(o => o.Updator, model.Updator)
                    .Set(o => o.UpdateTime, model.UpdateTime);
                await UpdateOneAsync(filter, updater);
            }
            else
            {
                model.CreateTime = DateTime.Now;
                await InsertOne(model);
            }
        }

        public async Task InsertOne(Mc.Custom.Entity.WeiXin.WeiXinMemberCardActivateConfig model)
        {
            await InsertAsync(model);
        }
    }
}
