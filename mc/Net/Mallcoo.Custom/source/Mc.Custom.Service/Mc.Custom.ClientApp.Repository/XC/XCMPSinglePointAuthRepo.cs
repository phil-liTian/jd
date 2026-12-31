using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XC
{
    public class XCMPSinglePointAuthRepo : CustomBaseRepository_Mongo<XCMPSinglePointAuth, long>
    {
        public async Task<XCMPSinglePointAuth> GetAsync(string ticket)
        {
            return await GetAsync(o => o.Ticket == ticket && o.IsDel == false);
        }

        public async Task<bool> Auth(string ticket)
        {
            return await ExistsAsync(o => o.Ticket == ticket && o.ExpiredTime > DateTime.Now && o.IsDel == false);
        }

        public async Task Save(XCMPSinglePointAuth entity)
        {
            if (false == await ExistsAsync(o => o.AccountID == entity.AccountID))
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = DateTime.Now;
                var updater = Update
                    .Set(o => o.Ticket, entity.Ticket)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.ExpiredTime, entity.ExpiredTime)
                    .Set(o => o.IsDel, false);
                await UpdateOneAsync(Filter.Where(o => o.AccountID == entity.AccountID), update: updater);
            }
        }
    }
}
