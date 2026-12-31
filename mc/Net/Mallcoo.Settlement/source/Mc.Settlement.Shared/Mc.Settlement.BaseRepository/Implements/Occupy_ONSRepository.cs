using MallCoo.Framework.MongoDB;
using Mc.Settlement.Repository.Base;
using Mc.Settlement.Repository.Model;
using Mc.Settlement.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Settlement.Repository.Implements
{
    public class Occupy_ONSRepository : BaseRepository<Occupy_ONS, long>
    {
        public Occupy_ONSRepository(IRepositoryModel rModel) : base(rModel)
        {
        }

        public async Task<Occupy_ONS> GetByMallIdAndRefId(long mallId, long cashPlatformID, long cashBusinessID, string refId)
        {
            var filter = Filter.Eq(nameof(Occupy_ONS.MallID), mallId);
            filter = Filter.And(filter, Filter.Eq(nameof(Occupy_ONS.CashPlatformID), cashPlatformID),
                Filter.Eq(nameof(Occupy_ONS.CashBusinessID), cashBusinessID),
                Filter.Eq(nameof(Occupy_ONS.Status), Enum.Status.Normal),
                Filter.Eq(nameof(Occupy_ONS.MsgStatus), 1),
                Filter.Eq(nameof(Occupy_ONS.LockSate), 0),
                Filter.Eq(nameof(Occupy_ONS.RefID), refId));
            var update = Occupy_ONSRepository.Update.Set(x => x.StartTime, DateTime.Now).Set(x => x.LockSate, 1);
            return await base.FindOneAndUpdateAsync(filter, update);
        }
    }
}
