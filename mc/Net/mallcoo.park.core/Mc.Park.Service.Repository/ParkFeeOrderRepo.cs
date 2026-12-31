using MallCoo.Framework.MongoDB;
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
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 订单列表
    /// </summary>
    public class ParkFeeOrderRepo : BaseRepository<Entity.ParkFeeOrder, long>
    {
        public ParkFeeOrderRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<Entity.ParkFeeOrder> GetWaitedParkFeeOrder(long MallID, long UID, DateTime ExpireDate)
        {
            var projection = Projection.Include(x => x.OrderPrice).Include(x => x.FreeAmount).Include(x => x.PlateNo).Include(x => x.Barcode).Include(x => x.OrderTradeNo).Include(x => x.CreateTime);
            var filter = GetWaitedFilter(MallID, UID, ExpireDate);
            var list = await GetAsync(filter, projection, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetWaitedFilter(long MallID, long UID, DateTime ExpireDate)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && x.UID == UID && x.OrderStatus == Enum.PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess && x.CreateTime > ExpireDate));   
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<Entity.ParkFeeOrder>> GetOrderItemList(long mallID, DateTime start, DateTime end, Enum.ParkOrderStatus ParkOrderStatus = Enum.ParkOrderStatus.Success, Enum.ExternCallStatus ExternCallStatus = Enum.ExternCallStatus.NotCall, int pageIndex = 1, int pageSize = 10)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetListFilter(mallID, start, end, ParkOrderStatus, ExternCallStatus);
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetListFilter(long mallID, DateTime start, DateTime end, Enum.ParkOrderStatus ParkOrderStatus = Enum.ParkOrderStatus.Success, Enum.ExternCallStatus ExternCallStatus = Enum.ExternCallStatus.NotCall)
        {
            DateTime df = start;
            DateTime dfEnd = end;
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && dfEnd > x.CreateTime && x.CreateTime > df));
            filterList.Add(Filter.Where(x => (x.ParkOrderStatus == ParkOrderStatus)));
            if(ExternCallStatus != Enum.ExternCallStatus.NotCall)
            {
               filterList.Add(Filter.Where(x => (x.ExternCallStatus == ExternCallStatus)));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public Task<Entity.ParkFeeOrder> FindOneAndUpdateAsync(Expression<Func<Entity.ParkFeeOrder, bool>> filterExp, Func<UpdateDefinitionBuilder<Entity.ParkFeeOrder>, UpdateDefinition<Entity.ParkFeeOrder>> updateExp, bool isUpsert = false, Expression<Func<Entity.ParkFeeOrder, object>> sortExp = null, SortType sortType = SortType.Ascending, WriteConcern writeConcern = null)
        {
            var sort = CreateSortDefinition(sortExp, sortType);

            return FindOneAndUpdateAsync(filterExp, updateExp, isUpsert, sort, writeConcern);
        }

        public async Task<List<Entity.ParkFeeOrder>> GetList(int pageIndex = 1, int pageSize = 10)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetFilter();
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount()
        {
            var filter = GetFilter();
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetFilter()
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => (x.MallAmountOffset > 0 || x.MallTimeOffset > 0) || (x.MemberRightAmountOffset > 0 || x.MemberRightTimeOffset > 0)
            || (x.BonusAmountOffset > 0 || x.BonusTimeOffset > 0) || (x.CouponAmountOffset > 0 || x.CouponTimeOffset > 0)
            ));
            var filter = Filter.And(filterList);  
            return filter;
        }

        /// <summary>
        /// 获取指定天数内已支付交易成功订单，并且（交易编号，支付时间，支付方式，退款状态）任一个待补齐的订单
        /// </summary>
        /// <param name="day">指定多少天内</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkFeeOrder>> GetPayList(int day = 2, int pageIndex = 1, int pageSize = 20)
        {
            //只针对OrderTradeNo进行返回
            var projection = Projection.Include(x => x.OrderTradeNo).Include(x => x.CreateTime);
            var filter = GetPayFilter();
            var list = await GetListAsync(filter: filter,projection: projection, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取指定天数内已支付交易成功订单，并且支付时间）待补齐的订单
        /// </summary>
        /// <param name="day">指定多少天内</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Entity.ParkFeeOrder>> GetPayList2(int day = 2, int pageIndex = 1, int pageSize = 20)
        {
            //只针对OrderTradeNo进行返回
            var projection = Projection.Include(x => x.OrderTradeNo).Include(x => x.CreateTime);
            var filter = GetPayFilter2();
            var list = await GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }


        /// <summary>
        /// 获取指定天数内已支付交易成功订单，并且（交易编号，支付时间，支付方式，退款状态）任一个待补齐的订单
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        public FilterDefinition<Entity.ParkFeeOrder> GetPayFilter(int day = 2)
        {
            DateTime df = DateTime.Parse("0001-01-01 00:00:00");
            List <FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            //filterList.Add(Filter.Where(x => DateTime.Now.AddMinutes(-20) > x.CreateTime  && x.CreateTime > DateTime.Now.AddDays(-day) && x.OrderPrice > 0
            //&& x.PayStatus == Mc.Mall.Enum.PayOrderStatus.Payed
            //&& (x.ParkOrderStatus == Enum.ParkOrderStatus.Success)
            //&& (x.PaymentPlatformTradeNo == null || x.PaymentPlatformTradeNo == "" || x.PayTime == null || x.PayTime.Value == df || x.PayType == Mall.Enum.PayType.NoSelect || x.ParkRefundStatus == Enum.ParkRefundStatus.Empty)));
            filterList.Add(Filter.Where(x => DateTime.Now.AddMinutes(-20) > x.CreateTime && x.CreateTime > DateTime.Now.AddDays(-day) && x.OrderPrice > 0
            && x.PayStatus == Enum.PayOrderStatus.Payed
            && x.ParkOrderStatus == Enum.ParkOrderStatus.Success && x.PayTime == null));
            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 获取指定天数内已支付交易成功订单，并且（交易编号，支付时间）待补齐的订单
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        public FilterDefinition<Entity.ParkFeeOrder> GetPayFilter2(int day = 2)
        {
            DateTime df = DateTime.Parse("0001-01-01 00:00:00");
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => DateTime.Now.AddMinutes(-20) > x.CreateTime && x.CreateTime > DateTime.Now.AddDays(-day) && x.OrderPrice > 0
            && x.PayStatus == Enum.PayOrderStatus.Payed
            && x.ParkOrderStatus == Enum.ParkOrderStatus.Success && x.PayTime == df));
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<Entity.ParkFeeOrder>> GetOrderList(long mallID, string plateNo, DateTime start, DateTime end, int pageIndex = 1, int pageSize = 20)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetOrderFilter(mallID, plateNo, start, end);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 获取指定天数内已支付交易成功订单，并且（交易编号，支付时间，支付方式，退款状态）任一个待补齐的订单
        /// </summary>
        /// <param name="day"></param>
        /// <returns></returns>
        public FilterDefinition<Entity.ParkFeeOrder> GetOrderFilter(long mallID, string plateNo, DateTime start, DateTime end)
        {
            //DateTime df = DateTime.Parse("2019-01-01 00:00:00");&& x.OrderPrice > 0
            //DateTime dfEnd = DateTime.Parse("2019-04-16 00:00:00");            && x.PayStatus == Mc.Mall.Enum.PayOrderStatus.Payed
            DateTime df = start;
            DateTime dfEnd =end;
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && dfEnd > x.CreateTime && x.CreateTime > df
            && (x.ParkOrderStatus == Enum.ParkOrderStatus.Success)
            && (x.PlateNo == plateNo)));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<Entity.ParkFeeOrder>> GetOrderListByCreateTime(DateTime start, DateTime end, int pageIndex = 1, int pageSize = 20)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetOrderListByCreateTimeFilter(start, end);
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetOrderListByCreateTimeFilter(DateTime start, DateTime end)
        {
            //DateTime df = DateTime.Parse("2019-01-01 00:00:00");&& x.OrderPrice > 0
            //DateTime dfEnd = DateTime.Parse("2019-04-16 00:00:00");            && x.PayStatus == Mc.Mall.Enum.PayOrderStatus.Payed
            DateTime df = start;
            DateTime dfEnd = end;
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => dfEnd > x.CreateTime && x.CreateTime > df
            && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail) && x.PayStatus == PayOrderStatus.WaitPay && x.OrderPrice > 0));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<Entity.ParkFeeOrder>> GetOrderListByPlateNo(long MallID, string plateNo)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetOrderListByPlateNoFilter(MallID, plateNo);
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetOrderListByPlateNoFilter(long MallID, string plateNo)
        {
            DateTime dfEnd = DateTime.Now;
            DateTime df = dfEnd.AddDays(-7);
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && dfEnd > x.CreateTime && x.CreateTime >= df && x.PlateNo == plateNo));
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<Entity.ParkFeeOrder>> GetOrderListByTime(long MallID, string plateNo, DateTime startTime, DateTime endTime)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetOrderListByTimeFilter(MallID, plateNo, startTime, endTime);
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetOrderListByTimeFilter(long MallID, string plateNo, DateTime startTime, DateTime endTime)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && endTime >= x.CreateTime && x.CreateTime >= startTime && x.PlateNo == plateNo && x.PayChannel != 1));
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<Entity.ParkFeeOrder>> GetOrderListForInvoice(long MallID, long uid, string UUID, bool isCheckInvoice, int pageIndex, int pageSize)
        {
            var projection = Projection.Exclude(x => x.Memo).Exclude(x => x.Extensions);
            var filter = GetOrderListForInvoiceFilter(MallID, uid, UUID, isCheckInvoice);
            var list = await GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.ParkFeeOrder> GetOrderListForInvoiceFilter(long MallID, long uid, string UUID, bool isCheckInvoice)
        {
            List<FilterDefinition<Entity.ParkFeeOrder>> filterList = new List<FilterDefinition<Entity.ParkFeeOrder>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && x.OrderPrice > 0 && ((x.PayChannel == 0 && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)
         || ((x.PayChannel == 2 || x.PayChannel == 1) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success))));
            if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                filterList.Add(Filter.Where(x => x.UID == 0 && x.UUID == UUID));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }
            if (isCheckInvoice)
            {
                filterList.Add(Filter.Where(x => x.InvoiceStatus == InvoiceStatesType.Success));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.InvoiceStatus != InvoiceStatesType.Success));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
