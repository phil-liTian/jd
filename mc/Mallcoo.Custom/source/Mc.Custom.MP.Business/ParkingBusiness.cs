using Mc.Custom.Entity.Parking;
using Mc.Custom.Enum.Parking;
using Mc.Custom.MP.Repository.Parking;
using Mc.Mall.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class ParkingBusiness
    {
        private static ParkingAreaRepository parkingAreaRepository = MongoDB.Repository.RepositoryContainer.Resolve<ParkingAreaRepository>();
        private static ParkingReservationOrderRepository parkingReservationOrderRepository = MongoDB.Repository.RepositoryContainer.Resolve<ParkingReservationOrderRepository>();
        private static ParkingReservationStatisticsRepository parkingReservationRecordRepository = MongoDB.Repository.RepositoryContainer.Resolve<ParkingReservationStatisticsRepository>();

        //public static async Task<LeaseConfig> GetConfigAsync(long mallId)
        //{
        //    return await leaseConfigRepository.GetAsync(mallId);
        //}

        //public static async Task<bool> ConfigExists(long mallId)
        //{
        //    return await leaseConfigRepository.ExistsAsync(mallId);
        //}

        //public static async Task AddConfigAsync(LeaseConfig leaseConfig)
        //{
        //    await leaseConfigRepository.AddAsync(leaseConfig);
        //}

        //public static async Task UpdateConfigAsync(LeaseConfig leaseConfig)
        //{
        //    await leaseConfigRepository.UpdateAsync(leaseConfig);
        //}

        public static async Task<Tuple<List<ParkingArea>, long>> GetParkingAreaListAsync(long mallId, int pageIndex, int pageSize, string name, long? id, ParkingReservationDateLimit? leaseDateLimit)
        {
            return await parkingAreaRepository.GetListAsync(mallId, pageIndex, pageSize, name, id, leaseDateLimit);
        }

        public static async Task<ParkingArea> GetParkingAreaAsync(long mallId, long id)
        {
            return await parkingAreaRepository.GetAsync(mallId, id);
        }
        public static async Task<ParkingArea> GetParkingAreaFirstAsync(long mallId)
        {
            return await parkingAreaRepository.GetFirstAsync(mallId);
        }
        public static async Task<bool> ParkingAreaExists(long mallId, long id)
        {
            return await parkingAreaRepository.ExistsAsync(mallId, id);
        }
        public static async Task AddParkingAreaAsync(ParkingArea itemInfo)
        {
            await parkingAreaRepository.AddAsync(itemInfo);
        }
        public static async Task UpdateParkingAreaAsync(ParkingArea itemInfo)
        {
            var _temp = await parkingAreaRepository.GetAsync(o => o.MallID == itemInfo.MallID && o.ID == itemInfo.ID);
            if (_temp.ReservationCount > itemInfo.InventoryCount)
            {
                throw new ArgumentOutOfRangeException("InventoryCount", "总车位数不能小于已预约数量");
            }
            itemInfo.ReservationCount = _temp.ReservationCount;
            var _t = JsonConvert.DeserializeObject<ParkingArea>(JsonConvert.SerializeObject(itemInfo));
            _t.Logs = null;

            itemInfo.Logs = _temp.Logs;

            if (itemInfo.Logs == null)
            {
                itemInfo.Logs = new List<object>();
            }
            if (itemInfo.Logs.Count == 10)
            {
                itemInfo.Logs.RemoveAt(0);
            }
            itemInfo.Logs.Add(_t);
            await parkingAreaRepository.UpdateAsync(itemInfo);
        }
        public static async Task ParkingAreaChangeStatusAsync(ParkingArea itemInfo)
        {
            await parkingAreaRepository.ChangeStatusAsync(itemInfo);
        }

        public static async Task ParkingAreaChangeRankAsync(ParkingArea itemInfo, int rank)
        {
            await parkingAreaRepository.ChangeRankAsync(itemInfo, rank);
        }
        public static async Task<bool> ParkingAreaChangeInventoryAsync(ParkingArea itemInfo, int num)
        {
            return await parkingAreaRepository.ChangeInventoryAsync(itemInfo, num);
        }
        public static async Task<ParkingReservationOrder> GetOrderAsync(long mallId, string orderNo)
        {
            return await parkingReservationOrderRepository.GetAsync(mallId, orderNo);
        }
        public static async Task<ParkingReservationOrder> GetOrderAsync(long mallId, long id)
        {
            return await parkingReservationOrderRepository.GetAsync(mallId, id);
        }
        public static async Task ChangeOrderStatusAsync(ParkingReservationOrder entity)
        {
            await parkingReservationOrderRepository.ChangeStatusByOrderNoAsync(entity);
        }
        public static async Task<Tuple<List<ParkingReservationOrder>, long>> GetOrderListAsync(long mallId, DateTime? enterTimeStart, DateTime? enterTimeEnd, DateTime? payTimeStart, DateTime? payTimeEnd, DateTime? leaveTimeStart, DateTime? leaveTimeEnd, DateTime? reservationTimeStart, DateTime? reservationTimeEnd, ParkingReservationOrderStatus? status, string cardNo, string areaName, string mobile, string orderNo, string plateNo, Enum.Parking.ParkingReservationPayMethod? payMethod, int pageIndex = 1, int pageSize = 10, bool? isReservation = null)
        {
            return await parkingReservationOrderRepository.GetListAsync(mallId, enterTimeStart, enterTimeEnd, payTimeStart, payTimeEnd, leaveTimeStart, leaveTimeEnd, reservationTimeStart, reservationTimeEnd, status, cardNo, areaName, mobile, orderNo, plateNo, payMethod, pageIndex, pageSize, isReservation);
        }

        public static async Task UpdateReservationOrder(ParkingReservationOrder order)
        {
            await parkingReservationOrderRepository.UpdateOneAsync(o => o.MallID == order.MallID && o.ID == order.ID, order);
        }

        /// <summary>
        /// 更新库存
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="parkAreaId"></param>
        /// <param name="uid"></param>
        /// <param name="num">正为增加库存，负为减少库存</param>
        /// <param name="isTrdInventory"></param>
        /// <returns></returns>
        public static async Task ChangeInventory(long mallid, long parkAreaId, long uid, int num, bool isTrdInventory)
        {
            //更新库存
            if (!isTrdInventory)
            {
                var parkArea = await parkingAreaRepository.IncInventory(parkAreaId, num);
                if (parkArea.Inventory < 0)
                {
                    //回滚库存
                    await parkingAreaRepository.IncInventory(parkAreaId, -num);
                    throw new ArgumentOutOfRangeException("Inventory", "库存不足");
                }
            }
            //更新预约数
            await parkingReservationRecordRepository.UpdateReservationCount(mallid, parkAreaId, uid, -num);
        }

        ///// <summary>
        ///// 租借流程-恢复库存
        ///// </summary>
        ///// <param name="config"></param>
        ///// <param name="order"></param>
        ///// <returns></returns>
        //public static async Task RevertStock(LeaseConfig config, LeaseOrder order)
        //{
        //    var leaseItem = await leaseItemInfoRepository.IncInventory(order.LID, order.Num);
        //    if (config.LeaseCountLimit > 0)
        //    {
        //        await bookStatisticsRepository.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
        //    }
        //    // 租借数量限制
        //    if (leaseItem.LeaseLimit > 0)
        //    {
        //        await bookStatisticsRepository.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
        //    }
        //}


    }
}
