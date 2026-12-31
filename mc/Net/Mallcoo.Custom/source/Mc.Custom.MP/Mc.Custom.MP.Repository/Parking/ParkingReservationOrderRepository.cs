using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Parking
{
    public class ParkingReservationOrderRepository : CustomBaseRepository_Mongo<ParkingReservationOrder, long>
    {
        public async Task<ParkingReservationOrder> GetAsync(long mallId, string orderNo)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId && o.OrderNo == orderNo));
        }
        public async Task<ParkingReservationOrder> GetAsync(long mallId, long id)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId && o.ID == id));
        }
        /// <summary>
        /// 后台列表  （不显示预约失败订单）
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="enterTimeStart"></param>
        /// <param name="enterTimeEnd"></param>
        /// <param name="payTimeStart"></param>
        /// <param name="payTimeEnd"></param>
        /// <param name="leaveTimeStart"></param>
        /// <param name="leaveTimeEnd"></param>
        /// <param name="reservationTimeStart"></param>
        /// <param name="reservationTimeEnd"></param>
        /// <param name="status"></param>
        /// <param name="cardNo"></param>
        /// <param name="areaName"></param>
        /// <param name="mobile"></param>
        /// <param name="orderNo"></param>
        /// <param name="plateNo"></param>
        /// <param name="payMethod"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ParkingReservationOrder>, long>> GetListAsync(long mallId, DateTime? enterTimeStart, DateTime? enterTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? leaveTimeStart, DateTime? leaveTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, ParkingReservationOrderStatus? status, string cardNo, string areaName, string mobile, string orderNo, string plateNo, Enum.Parking.ParkingReservationPayMethod? payMethod, int pageIndex = 1, int pageSize = 10, bool? isReservation = null)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (isReservation.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.IsReservation == isReservation.Value));
            }
            if (enterTimeStart.HasValue)
            {
                where = Filter.And(where, Filter.Gt(o => o.EnterTime, enterTimeStart.Value));
            }
            if (enterTimeEnd.HasValue)
            {
                where = Filter.And(where, Filter.Lte(o => o.EnterTime, enterTimeEnd.Value));
            }
            if (payTimeStart.HasValue)
            {
                where = Filter.And(where, Filter.Gt(o => o.PayTime, payTimeStart.Value));
            }
            if (payTimeEnd.HasValue)
            {
                where = Filter.And(where, Filter.Lte(o => o.PayTime, payTimeEnd.Value));
            }
            if (leaveTimeStart.HasValue)
            {
                where = Filter.And(where, Filter.Gt(o => o.LeaveTime, leaveTimeStart.Value));
            }
            if (leaveTimeEnd.HasValue)
            {
                where = Filter.And(where, Filter.Lte(o => o.LeaveTime, leaveTimeEnd.Value));
            }
            if (reservationTimeStart.HasValue)
            {
                where = Filter.And(where, Filter.Gt(o => o.ReservationTime, reservationTimeStart.Value));
            }
            if (reservationTimeEnd.HasValue)
            {
                where = Filter.And(where, Filter.Lte(o => o.ReservationTime, reservationTimeEnd.Value));
            }
            if (status.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.Status == status.Value));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                where = Filter.And(where, Filter.Where(o => o.CardNo == cardNo));
            }
            if (!string.IsNullOrEmpty(areaName))
            {
                where = Filter.And(where, Filter.Eq(o => o.AreaName, areaName));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Eq(o => o.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                where = Filter.And(where, Filter.Where(o => o.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(plateNo))
            {
                where = Filter.And(where, Filter.Eq(o => o.PlateNo, plateNo));
            }
            if (payMethod.HasValue)
            {
                where = Filter.And(where, Filter.Where(o => o.PayMethod == payMethod.Value));
            }
            var sort = Sort.Descending(o => o.ID);
            var count = await CountAsync(where);
            var data = await GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ParkingReservationOrder>, long>(data, count);
        }
        public async Task<List<ParkingReservationOrder>> GetListAsync(long mallId, List<ParkingReservationOrderStatus> statusList, string orderNo, string mobile, int pageIndex = 1, int pageSize = 10)
        {
            var where = Filter.Where(o => o.MallID == mallId);
            if (statusList != null)
            {
                where = Filter.And(where, Filter.In(o => o.Status, statusList));
            }
            if (!string.IsNullOrEmpty(orderNo))
            {
                where = Filter.And(where, Filter.Where(o => o.OrderNo == orderNo));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                where = Filter.And(where, Filter.Where(o => o.Mobile == mobile));
            }
            var sort = Sort.Descending(o => o.CreateTime);
            return await GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        public async Task LeaseByOrderNoAsync(ParkingReservationOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<ParkingReservationOrder>.Update
                .Set(o => o.EnterTime, DateTime.Now)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }

        public async Task RemandByOrderNoAsync(ParkingReservationOrder entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<ParkingReservationOrder>.Update
                .Set(o => o.LeaveTime, DateTime.Now)
                .Set(o => o.RefundOrderNo, entity.RefundOrderNo)
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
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
                .Set(o => o.MPOperationMessage, entity.MPOperationMessage)
                );
        }

        ///// <summary>
        ///// 退款  更新状态为退款中，修改退款单号refundOrderID
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public async Task Refund(ParkingReservationOrder entity)
        //{
        //    await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<ParkingReservationOrder>.Update
        //        .Set(o => o.Status, ParkingReservationOrderStatus.Refunding)
        //        .Set(o => o.refundOrderID, entity.refundOrderID)
        //        .Set(o => o.UpdateTime, DateTime.Now)
        //        .Set(o => o.Logs, entity.Logs)
        //        );
        //}

        ///// <summary>
        ///// 退款失败  更新状态为退款失败，修改退款单号refundOrderID
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public async Task RefundFaild(LeaseOrder entity)
        //{
        //    await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<LeaseOrder>.Update
        //        .Set(o => o.Status, LeaseOrderStatus.RefundFailed)
        //        .Set(o => o.refundOrderID, entity.refundOrderID)
        //        .Set(o => o.UpdateTime, DateTime.Now)
        //        .Set(o => o.Logs, entity.Logs)
        //        );
        //}
    }
}
