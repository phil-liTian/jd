using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 停车费减免
    /// </summary>
    public class ShopReductionFactoryRepo : BaseRepository<ShopReduction, long>
    {
        public ShopReductionFactoryRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="rightsStatus"></param>
        /// <returns></returns>
        public async Task UpdateStatus(long ID, RightsStatus rightsStatus)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == ID, x => x.Set(m => m.Status, rightsStatus)
            .Set(m => m.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="OrderTradeNo"></param>
        /// <param name="PlateNo"></param>
        /// <param name="OrderPrice"></param>
        /// <returns></returns>
        public async Task<bool> DeductGrant(long ID, string OrderTradeNo, string PlateNo, double OrderPrice)
        {
            var r = await base.FindOneAndUpdateAsync(x => x.ID == ID, x => x.Set(z => z.Status, RightsStatus.Used).Set(z => z.OrderTradeNo, OrderTradeNo)
                   .Set(z => z.UpdateTime, DateTime.Now).Set(z => z.PlateNo, PlateNo).Set(z => z.OrderPrice, OrderPrice)
                    , writeConcern: WriteConcern.Acknowledged);
            return r != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<long> AddModel(ShopReduction entity)
        {
            await base.InsertAsync(entity);
            return entity.ID;
        }

        /// <summary>
        /// 获取订单列表 (当天订单)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<ShopReduction>> GetOrderListByDay(long mallID, long shopID, DateTime date, int pageIndex, int pageSize)
        {
            var filter = GetOrderListByDayFilter(mallID, shopID, date);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.OperateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public FilterDefinition<ShopReduction> GetOrderListByDayFilter(long mallID, long shopID, DateTime date)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();

            var year = date.Year;
            var month = date.Month;
            var day = date.Day;
            var start = new DateTime(year, month, day, 0, 0, 0);
            var end = new DateTime(year, month, day, 23, 59, 59);

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.OperateType == Enum.OperateType.Grant && x.OperateTime >= start && x.OperateTime <= end));

            //if (shopID > 0)
            {
                filterList.Add(Filter.Where(x => x.ShopID == shopID));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 查询余额变动
        /// </summary>
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopReduction>> GetChangeList(long mallID, long shopID, int pageIndex, int pageSize)
        {
            var filter = GetChangeListFilter(mallID, shopID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.OperateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public FilterDefinition<ShopReduction> GetChangeListFilter(long mallID, long shopID)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && ( x.OperateType == Enum.OperateType.Decrease || x.OperateType == Enum.OperateType.Increase) ));

            //if (shopID > 0)
            {
                filterList.Add(Filter.Where(x => x.ShopID == shopID));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 在指定商场获取对应订单的减免条数
        /// </summary>
        /// <param name="TradeNo"></param>
        /// <returns></returns>
        public async Task<List<ShopReduction>> GetListByOrderTradeNo(string OrderTradeNo)
        {
            var filter = GetOrderTradeNoFilter(OrderTradeNo);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public FilterDefinition<ShopReduction> GetOrderTradeNoFilter(string OrderTradeNo)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();
            filterList.Add(Filter.Where(x => x.OrderTradeNo == OrderTradeNo && x.OperateType == Enum.OperateType.Grant && x.Status == Enum.RightsStatus.Used));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 在指定商场获取对应车牌的减免条数
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="PlateNo"></param>
        /// <param name="TradeNo"></param>
        /// <returns></returns>
        public async Task<List<ShopReduction>> GetListByPlateNo(long MallID, string PlateNo, string TradeNo = "")
        {
            var filter = GetFilter(MallID, PlateNo, TradeNo);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="PlateNo"></param>
        /// <param name="TradeNo"></param>
        /// <returns></returns>
        public FilterDefinition<ShopReduction> GetFilter(long MallID, string PlateNo, string TradeNo)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && x.PlateNo == PlateNo 
            && x.OperateType == Enum.OperateType.Grant && x.Status == Enum.RightsStatus.Normal));
            if (!string.IsNullOrWhiteSpace(TradeNo))
            {
                filterList.Add(Filter.Where(x => x.TradeNo == TradeNo));
            }
            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 过期订单
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopReduction>> GetOverDateList(int hours, int pageIndex, int pageSize)
        {
            var filter = GetOverDateListFilter(hours);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.OperateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<ShopReduction> GetOverDateListFilter(int hours = -1440)
        {
            List<FilterDefinition<ShopReduction>> filterList = new List<FilterDefinition<ShopReduction>>();

            filterList.Add(Filter.Where(x => x.OperateTime < DateTime.Now.AddMinutes(hours) && x.OperateType == OperateType.Grant && x.Status == RightsStatus.Normal));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
    /// <summary>
    /// 使用记录按天统计表
    /// </summary>
    public class ShopReductionDayStatisticRepo : BaseRepository<ShopReductionDayStatistic, string>
    {
        public ShopReductionDayStatisticRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 查询天统计
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopReductionDayStatistic>> GetGroupOrderList(long mallID, long shopID, int pageIndex, int pageSize)
        {
            var filter = GetGroupOrderListFilter(mallID, shopID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public FilterDefinition<ShopReductionDayStatistic> GetGroupOrderListFilter(long mallID, long shopID)
        {
            List<FilterDefinition<ShopReductionDayStatistic>> filterList = new List<FilterDefinition<ShopReductionDayStatistic>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));

            //if (shopID > 0)
            {
                filterList.Add(Filter.Where(x => x.ShopID == shopID));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<bool> OperateItem(long mallID, long shopID, int Amount, DateTime date)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallID), Filter.Eq(x => x.CreateDate, date.Date));
            //if (shopID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.ShopID, shopID));
            }
            filter &= Filter.Gte(x => x.TotalOrderPrice, Amount);
            var update = Update.Inc(x => x.TotalCount, -1).Inc(x => x.TotalOrderPrice, -Amount);
            var r = await FindOneAndUpdateAsync(filter, update);
            return r != null;
        }

    }
}
