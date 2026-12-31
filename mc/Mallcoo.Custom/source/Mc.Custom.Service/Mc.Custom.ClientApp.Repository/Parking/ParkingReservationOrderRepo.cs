using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Parking
{
    public class ParkingReservationOrderRepo : CustomBaseRepository_Mongo<ParkingReservationOrder, long>
    {
        public async Task UpdateStatus(long id, Enum.Parking.ParkingReservationOrderStatus status, List<Entity.Parking.ParkingReservationOrderLog> logs)
        {
            var result = await UpdateOneAsync(Filter.Where(o => o.ID == id), Update
                .Set(p => p.Status, status)
                .Set(p => p.Logs, logs)
                .Set(p => p.UpdateTime, DateTime.Now));
        }

        public async Task UpdateOne(ParkingReservationOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.ID == entity.ID), Update
                .Set(p => p.PayStatus, entity.PayStatus)
                .Set(p => p.RenewPayStatus, entity.RenewPayStatus)
                .Set(p => p.Status, entity.Status)
                .Set(p => p.TrdOrderNo, entity.TrdOrderNo)
                .Set(p => p.Logs, entity.Logs)
                .Set(p => p.UpdateTime, DateTime.Now));
        }

        public async Task InsertAsync(ParkingReservationOrder entity)
        {
            entity.CreateTime = DateTime.Now;
            await base.InsertAsync(entity);
        }

        public async Task ChangeStatusByOrderNoAsync(ParkingReservationOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.ID == entity.ID), Builders<ParkingReservationOrder>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.PayStatus, entity.PayStatus)
                .Set(o => o.IsRenew, entity.IsRenew)
                .Set(o => o.RenewPayStatus, entity.RenewPayStatus)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }
    }
}
