using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    ///  金茂会员权益
    /// </summary>
    public class JMRightUseInfoRepo : BaseRepository<JMRightUseInfo, string>
    {
        public JMRightUseInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 根据用户或车牌获取对应纪录, 暂时没有通过DiscountType进行处理。
        /// 如果单商场同时使用优惠，需要注意
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<JMRightUseInfo>> GetRecordList(long mallID, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "")
        {
            var filter = GetFilter(mallID, parkId, uid, plateNo, start, end, status, orderTradeNo);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 整合条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<JMRightUseInfo> GetFilter(long mallId, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "")
        {
            List<FilterDefinition<JMRightUseInfo>> filterList = new List<FilterDefinition<JMRightUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == status));

            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }

            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo != orderTradeNo));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= start.Value && x.CreateTime <= end.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 根据用户或车牌获取对应纪录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<JMRightUseInfo>> GetRecordListByMallList(List<long> mallIdList, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "")
        {
            var filter = GetFilterByMallList(mallIdList, parkId, uid, plateNo, start, end, status, orderTradeNo);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 整合条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<JMRightUseInfo> GetFilterByMallList(List<long> mallIdList, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "")
        {
            List<FilterDefinition<JMRightUseInfo>> filterList = new List<FilterDefinition<JMRightUseInfo>>();
            filterList.Add(Filter.Where(x => mallIdList.Contains(x.MallID) && x.Status == status));

            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }

            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo != orderTradeNo));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= start.Value && x.CreateTime <= end.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<JMRightUseInfo>> GetRecordListByType(long mallID, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "", string typeName = "", int discountType = 0, bool? isExclude = null)
        {
            var filter = GetFilterByType(mallID, parkId, uid, plateNo, start, end, status, orderTradeNo, typeName, discountType, isExclude);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 整合条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<JMRightUseInfo> GetFilterByType(long mallId, long parkId, long uid, string plateNo, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "", string typeName = "", int discountType = 0, bool? isExclude = null)
        {
            List<FilterDefinition<JMRightUseInfo>> filterList = new List<FilterDefinition<JMRightUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == status));

            if (!string.IsNullOrWhiteSpace(typeName))
            {
                filterList.Add(Filter.Where(x => x.Identify == typeName));
            }

            if (discountType > 0)
            {
                filterList.Add(Filter.Where(x => x.DiscountType == discountType));
            }

            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }

            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo != orderTradeNo));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= start.Value && x.CreateTime <= end.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
            }

            if (isExclude.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsExclude == isExclude.Value));
            }
            

            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 使用核销时间，UpdateTime来确认实际核销时间
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="status"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="discountType"></param>
        /// <returns></returns>
        public async Task<List<JMRightUseInfo>> GetListByTypeWithUID(long mallID, long parkId, long uid, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "", int discountType = 4)
        {
            var filter = GetFilterListByTypeWithUID(mallID, parkId, uid, start, end, status, orderTradeNo, discountType);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 整合条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<JMRightUseInfo> GetFilterListByTypeWithUID(long mallId, long parkId, long uid, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "", int discountType = 4)
        {
            List<FilterDefinition<JMRightUseInfo>> filterList = new List<FilterDefinition<JMRightUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == status));

            if (discountType > 0)
            {
                filterList.Add(Filter.Where(x => x.DiscountType == discountType));
            }

            if (uid > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == uid));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo != orderTradeNo));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UpdateTime >= start.Value && x.UpdateTime <= end.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UpdateTime >= DateTime.Now.Date && x.UpdateTime < DateTime.Now.AddDays(1).Date));
            }

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<JMRightUseInfo> GetModelByUID(long mallId, long parkId, long uid)
        {
            return await GetAsync(x => x.MallID == mallId && x.ParkID == parkId && x.UID == uid && x.Status == Status.Normal);
        }

        public async Task<JMRightUseInfo> GetModelByUIDAndTradeNo(long mallId, long parkId, long uid, string orderTradeNo)
        {
            return await GetAsync(x => x.MallID == mallId && x.ParkID == parkId && x.UID == uid && x.OrderTradeNo == orderTradeNo && !x.IsSendSuc);
        }

        /// <summary>
        /// 根据用户或车牌获取对应纪录, 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<JMRightUseInfo>> GetRecordLogList(long mallID, long parkId, string mobile, string plateNo, string typeName, DateTime? start = null, DateTime? end = null, Status status = Status.Freezed, string orderTradeNo = "", int discountType = 5)
        {
            var filter = GetRecordLogListFilter(mallID, parkId, mobile, plateNo, typeName, start, end, status, orderTradeNo, discountType);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
        }

        /// <summary>
        /// 整合条件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="parkId"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public FilterDefinition<JMRightUseInfo> GetRecordLogListFilter(long mallId, long parkId, string mobile, string plateNo, string typeName, DateTime? start, DateTime? end, Status status, string orderTradeNo, int discountType)
        {
            List<FilterDefinition<JMRightUseInfo>> filterList = new List<FilterDefinition<JMRightUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.Status == status));

            if (!string.IsNullOrWhiteSpace(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == mobile));
            }
            
            if (!string.IsNullOrWhiteSpace(typeName))
            {
                filterList.Add(Filter.Where(x => x.DiscountName == typeName));
            }

            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (!string.IsNullOrWhiteSpace(orderTradeNo))
            {
                filterList.Add(Filter.Where(x => x.OrderTradeNo != orderTradeNo));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= start.Value && x.CreateTime <= end.Value));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
