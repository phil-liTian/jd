using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Util;
using Mc.Custom.BaseRepository.Mongo;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Lease
{
    /// <summary>
    /// 物品租借订单
    /// </summary>
    public class LeaseOrderRepo
    {
        private static CustomBaseRepository_Mongo<LeaseOrder, long> leaseOrderRepo
            = ServiceContainer.Resolve<CustomBaseRepository_Mongo<LeaseOrder, long>>();

        public CustomBaseRepository_Mongo<LeaseOrder, long> Repository()
        {
            return leaseOrderRepo;
        }


        public async Task ChangeStatusByOrderNoAsync(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }
        public async Task ChangeUFStatusByOrderNoAsync(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.UFStatus, entity.UFStatus)
                .Set(o => o.UFUseBonus, entity.UFUseBonus)
                .Set(o => o.UFPayOrderID, null)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }
        /// <summary>
        /// 退款  更新状态为退款中，修改退款单号refundOrderID
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Refund(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, LeaseOrderStatus.Refunding)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.RemandTime, entity.RemandTime)
                .Set(o => o.RefundTime, entity.RefundTime)
                .Set(o => o.Logs, entity.Logs)
                );
        }


        /// <summary>
        /// 退款失败  更新状态为退款失败，修改退款单号refundOrderID
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task RefundFaild(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, LeaseOrderStatus.RefundFailed)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        /// <summary>
        /// 获取待归还订单 - 按归还截止时间
        /// </summary>
        /// <param name="span"></param>
        /// <returns></returns>
        public async Task<List<LeaseOrder>> GetWaitRemandList(DateTime tagTimeStart,DateTime tagTimeEnd)
        {
            var filter = Builders<LeaseOrder>.Filter.Eq(o => o.Status, LeaseOrderStatus.WaitRemand);
            filter = Builders<LeaseOrder>.Filter.And(filter, Builders<LeaseOrder>.Filter.Exists(o => o.RemandLimitTime, true));
            filter = Builders<LeaseOrder>.Filter.And(filter, Builders<LeaseOrder>.Filter.Gte(o => o.RemandLimitTime, tagTimeStart));
            filter = Builders<LeaseOrder>.Filter.And(filter, Builders<LeaseOrder>.Filter.Lt(o => o.RemandLimitTime, tagTimeEnd));
            return await leaseOrderRepo.GetListAsync(filter);
        }

        public async Task UpdateOneAsync(Expression<Func<LeaseOrder, bool>> filter, UpdateDefinition<LeaseOrder> update)
        {
            await leaseOrderRepo.UpdateOneAsync(filter, update);
        }

        public async Task<LeaseOrder> GetAsync(Expression<Func<LeaseOrder, bool>> filter)
        {
            return await leaseOrderRepo.GetAsync(filter);
        }

        public async Task<LeaseOrder> FindOneAndUpdateAsync(Expression<Func<LeaseOrder, bool>> filter, UpdateDefinition<LeaseOrder> update)
        {
            return await leaseOrderRepo.FindOneAndUpdateAsync(filter, update);
        }

        public async  Task InsertAsync(LeaseOrder leaseOrder)
        {
            await leaseOrderRepo.InsertAsync(leaseOrder);
        }

        public async Task RemandUpdateOrderStatusAsync(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.RemandTime, DateTime.Now)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.RemandAddress, entity.RemandAddress)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        public async Task LeaseByOrderNoAsync(LeaseOrder entity)
        {
            var now = DateTime.Now;
            entity.LeaseTime = now;
            if (entity.DateLimitType == LeaseDateLimitType.FixedTimeInterval)
            {
                entity.RemandLimitTime = entity.LeaseTime.Value.Date + entity.LeaseTimeLimit;
            }
            else if (entity.DateLimitType == LeaseDateLimitType.EffectiveTime)
            {
                entity.RemandLimitTime = entity.LeaseTime.Value + entity.LeaseTimeLimit;
            }
            entity.UpdateTime = now;
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.LeaseTime, entity.LeaseTime)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Logs, entity.Logs)
                .Set(o => o.RemandLimitTime, entity.RemandLimitTime)
                );
        }

        public async Task RemandByOrderNoAsync(LeaseOrder entity)
        {
            var now = DateTime.Now;
            entity.RemandTime = now;
            entity.UpdateTime = now;
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.RemandTime, entity.RemandTime)
                .Set(o => o.refundOrderID, entity.refundOrderID)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Logs, entity.Logs)
                );
        }
    }
}
