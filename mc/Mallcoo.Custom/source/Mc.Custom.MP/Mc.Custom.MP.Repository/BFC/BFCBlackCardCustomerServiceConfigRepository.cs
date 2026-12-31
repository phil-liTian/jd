using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BFC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.BFC
{
    public class BFCBlackCardCustomerServiceConfigRepository : CustomBaseRepository_Mongo<BFCBlackCardCustomerServiceConfig, long>
    {
        public async Task UpdateOneAsync(BFCBlackCardCustomerServiceConfig entity)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, entity.MallID), Filter.Eq(o => o.ID, entity.ID));
            await UpdateOneAsync(filter, Update
                .Set(o => o.Name, entity.Name)
                .Set(o => o.Mobile, entity.Mobile)
                .Set(o => o.PlateNos, entity.PlateNos)
                .Set(o => o.Mobiles, entity.Mobiles)
                .Set(o => o.IsAllDayNotify, entity.IsAllDayNotify)
                .Set(o => o.NotifyStartTime, entity.NotifyStartTime)
                .Set(o => o.NotifyEndTime, entity.NotifyEndTime)
                .Set(o => o.Status, 0)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                );
        }
        public async Task ChangeStatus(BFCBlackCardCustomerServiceConfig entity)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, entity.MallID), Filter.Eq(o => o.ID, entity.ID));
            await UpdateOneAsync(filter, Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                );
        }

        public async Task Delete(BFCBlackCardCustomerServiceConfig entity)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, entity.MallID), Filter.Eq(o => o.ID, entity.ID), Filter.Eq(o => o.IsDel, false));
            await UpdateOneAsync(filter, Update
                .Set(o => o.IsDel, true)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                );
        }
    }
}
