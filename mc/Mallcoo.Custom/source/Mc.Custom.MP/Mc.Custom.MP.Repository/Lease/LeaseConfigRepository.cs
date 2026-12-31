using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class LeaseConfigRepository : CustomBaseRepository_Mongo<LeaseConfig, long>
    {
        public async Task<LeaseConfig> GetAsync(long mallId)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId));
        }

        public async Task<bool> ExistsAsync(long mallId)
        {
            return await ExistsAsync(Filter.Where(o => o.MallID == mallId));
        }

        public async Task AddAsync(LeaseConfig entity)
        {
            entity.CreateTime = DateTime.Now;
            await InsertAsync(entity);
        }

        [BzLogAdviceAsync(
             BzType = 37,
             ConnName = "MongoDB_SP_Mall",
             DBName = "SP_Custom",
             EntityName = "Mc.Custom.Entity.Lease.LeaseConfig")]
        public async Task UpdateAsync(LeaseConfig entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID),
                Builders<LeaseConfig>.Update.Set(o => o.IsOnlyReservation, entity.IsOnlyReservation)
                .Set(o => o.MallName, entity.MallName)
                .Set(o => o.LeaseCountLimit, entity.LeaseCountLimit)
                .Set(o => o.DeliveryDeadline, entity.DeliveryDeadline)
                .Set(o => o.IsInventoryReminder, entity.IsInventoryReminder)
                .Set(o => o.InventoryLowNum, entity.InventoryLowNum)
                .Set(o => o.ReminderMobiles, entity.ReminderMobiles)
                .Set(o => o.ReminderBegin, entity.ReminderBegin)
                .Set(o => o.ReminderEnd, entity.ReminderEnd)
                .Set(o => o.OverdueInfo, entity.OverdueInfo)
                .Set(o => o.SuccessfullyBooked, entity.SuccessfullyBooked)
                .Set(o => o.AddressList, entity.AddressList)
                .Set(o => o.Address, entity.Address)
                .Set(o => o.Info, entity.Info)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o=>o.BonusExchange,entity.BonusExchange)
                .Set(o=>o.IsSameAddress,entity.IsSameAddress)
            );
        }
    }
}
