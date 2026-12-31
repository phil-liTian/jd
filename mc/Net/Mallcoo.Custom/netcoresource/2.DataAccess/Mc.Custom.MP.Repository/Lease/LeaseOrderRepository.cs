using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Lease
{
    public class LeaseOrderRepository
    {
        private static CustomBaseRepository_Mongo<LeaseOrder, long> leaseOrderRepo
                            = ServiceContainer.Resolve<CustomBaseRepository_Mongo<LeaseOrder, long>>();

        public CustomBaseRepository_Mongo<LeaseOrder, long> Repository()
        {
            return leaseOrderRepo;
        }

        public async Task<LeaseOrder> GetAsync(long mallId, string orderNo)
        {
            return await leaseOrderRepo.GetAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == mallId && o.OrderNo == orderNo));
        }
        public async Task<LeaseOrder> GetAsync(long mallId, long id)
        {
            return await leaseOrderRepo.GetAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == mallId && o.ID == id));
        }
        public async Task<Tuple<List<LeaseOrder>, long>> GetListAsync(long mallId, DateTime? leaseTimeStart, DateTime? leaseTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? remandTimeStart, DateTime? remandTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, LeaseOrderStatus? status, string cardNo, string lName, string mobile, string orderNo, Mc.Mall.Enum.PayType? payType, string receivekAddress, string remandAddress, int pageIndex = 1, int pageSize = 10)
        {
            var where = Builders<LeaseOrder>.Filter.Where(o => o.MallID == mallId);
            if (leaseTimeStart.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Gt(o => o.LeaseTime, leaseTimeStart.Value));
            }
            if (leaseTimeEnd.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Lte(o => o.LeaseTime, leaseTimeEnd.Value));
            }
            if (payTimeStart.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Gt(o => o.PayTime, payTimeStart.Value));
            }
            if (payTimeEnd.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Lte(o => o.PayTime, payTimeEnd.Value));
            }
            if (remandTimeStart.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Gt(o => o.RemandTime, remandTimeStart.Value));
            }
            if (remandTimeEnd.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Lte(o => o.RemandTime, remandTimeEnd.Value));
            }
            if (reservationTimeStart.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Gt(o => o.ReservationTime, reservationTimeStart.Value));
            }
            if (reservationTimeEnd.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Lte(o => o.ReservationTime, reservationTimeEnd.Value));
            }
            if (status.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Status == status.Value));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(lName))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.LName == lName));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(receivekAddress))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.ReceivekAddress.AddressId == receivekAddress));
            }
            if (!string.IsNullOrEmpty(remandAddress))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.RemandAddress.AddressId == remandAddress));
            }
            if (payType.HasValue)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.PayType == payType.Value));
            }
            var sort = Builders<LeaseOrder>.Sort.Descending(o => o.ID);
            var count = await leaseOrderRepo.CountAsync(where);
            var data = await leaseOrderRepo.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<LeaseOrder>, long>(data, count);
        }
        public async Task<List<LeaseOrder>> GetListAsync(long mallId, List<LeaseOrderStatus> statusList, string orderNo, string mobile, int pageIndex = 1, int pageSize = 10)
        {
            var where = Builders<LeaseOrder>.Filter.Where(o => o.MallID == mallId);
            if (statusList != null)
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.In(o => o.Status, statusList));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Mobile == mobile));
            }
            var sort = Builders<LeaseOrder>.Sort.Descending(o => o.CreateTime);
            return await leaseOrderRepo.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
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
        public async Task LossItemAsync(LeaseOrder entity)
        {
            var now = DateTime.Now;
            entity.UpdateTime = now;
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                .Set(o => o.Logs, entity.Logs)
                .Set(o => o.LossRemark, entity.LossRemark)
                );
        }

        public async Task ChangeStatusByOrderNoAsync(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, entity.Status)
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
                .Set(o => o.Logs, entity.Logs)
                );
        }


        /// <summary>
        /// 退款  更新状态为退款成功
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task RefundSuccess(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.Status, LeaseOrderStatus.Success)
                .Set(o => o.UpdateTime, DateTime.Now)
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

        public async Task<List<LeaseOrder>> GetListByAddressAsync(long mallId, long lid, string address, int pageIndex = 1, int pageSize = 10)
        {
            var where = Builders<LeaseOrder>.Filter.Where(o => o.MallID == mallId && o.LID == lid);
            if (!string.IsNullOrEmpty(address))
            {
                where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.ReceivekAddress.AddressId == address));
            }
            where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Status > LeaseOrderStatus.Close));
            where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Status < LeaseOrderStatus.WaitUFPay));//20230831增加已归还待支付
            where = Builders<LeaseOrder>.Filter.And(where, Builders<LeaseOrder>.Filter.Where(o => o.Status != LeaseOrderStatus.Loss));

            var sort = Builders<LeaseOrder>.Sort.Descending(o => o.CreateTime);
            return await leaseOrderRepo.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }


        public async Task RemandUpdateOrderRemandAddressAsync(LeaseOrder entity)
        {
            await leaseOrderRepo.UpdateOneAsync(Builders<LeaseOrder>.Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
                .Set(o => o.RemandTime, DateTime.Now)
                .Set(o => o.RemandAddress, entity.RemandAddress)
                );
        }

    }
}
