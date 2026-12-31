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
    public class DZDiscountUseInfoRepo : BaseRepository<DZDiscountUseInfo, string>
    {
        public DZDiscountUseInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        /// <summary>
        ///  获取用户在云尚的使用情况（type:yssszx_bonus）
        /// </summary>
        /// <returns></returns>
        public async Task<List<DZDiscountUseInfo>> GetRecordByTime(long mallID, long parkID, long uID, string plateNo, DateTime createTime)
        {
            var filter = GetRecordByTimeFilter(mallID, parkID, uID, createTime, plateNo, type: 3, identify: "yssszx_bonus");
            var list = await GetListAsync(filter: filter);
            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<DZDiscountUseInfo> GetRecordByTimeFilter(long mallID, long parkID, long uID, DateTime entryTime, string plateNo = "", int type = 0, string identify = "")
        {
            List<FilterDefinition<DZDiscountUseInfo>> filterList = new List<FilterDefinition<DZDiscountUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            if (uID > 0)
                filterList.Add(Filter.Where(x => x.UID == uID));
            if (!string.IsNullOrEmpty(plateNo))
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            if (parkID > 0)
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            filterList.Add(Filter.Where(x => x.CreateTime >= entryTime));
            if (type > 0)
                filterList.Add(Filter.Where(x => x.Type == type));
            if (!string.IsNullOrEmpty(identify))
                filterList.Add(Filter.Where(x => x.Identify == identify));
            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        ///  获取用户该日优惠使用之和
        /// 1.三里屯 （积分之和）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<int> GetSltBonusSum(long mallID, long parkID, long uID, string createTime)
        {
            var filter = GetFilter(mallID, parkID, uID, createTime);
            var list = await GetListAsync(filter: filter);
            if (list == null || list.Count == 0)
                return 0;
            return list.Sum(x => int.Parse(x.Identify));
        }

        /// <summary>
        ///  获取用户该日优惠使用之和
        /// 1.天河城停车券 （券数量之和）
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetCouponSum(long mallID, long parkID, long uID, string createTime, string plateNo)
        {
            var filter = GetFilter(mallID, parkID, uID, createTime, plateNo);
            var list = await GetListAsync(filter: filter);
            if (list == null || list.Count == 0)
                return 0;
            return list.Count;
        }

        /// <summary>
        /// 一个车牌当天是否使用
        /// 1.BFC 券 一天只能使用一次
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="uID"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<bool> CheckUsedToday(long mallID, long parkID, string plateNo, string createTime, int type, long uid = 0)
        {
            var filter = GetFilter(mallID, parkID, uid, createTime, plateNo, type);
            var entity = await GetAsync(filter: filter);
            return entity != null;//已使用
        }

        /// <summary>
        /// 一人或一个车牌当天是否使用
        /// 1.太古汇
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckUsedToday(long mallID, long uid, string plateNo, DateTime startTime, DateTime endTime)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UID == uid && x.CreateTime >= startTime && x.CreateTime <= endTime);
            var entity = await GetAsync(filter: filter);
            if (entity != null || (entity == null && string.IsNullOrWhiteSpace(plateNo)))
            {
                return entity != null;
            }
            else
            {
                filter = Filter.Where(x => x.MallID == mallID && x.PlateNo == plateNo && x.CreateTime >= startTime && x.CreateTime <= endTime);
                entity = await GetAsync(filter: filter);
                return entity != null;
            }
        }

        /// <summary>
        /// 使用次数
        /// 花果园 定制积分权益 使用次数限制
        /// </summary>
        /// <returns></returns>
        public async Task<long> UsedCount(long mallID, DateTime startTime, DateTime endTime, long uid)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.CreateTime >= startTime && x.CreateTime <= endTime && x.UID == uid);
            return await CountAsync(filter: filter);
        }

        /// <summary>
        /// 新天地优惠/券/积分使用次数
        /// </summary>
        /// <returns></returns>
        public async Task<long> XtdUsedCount(long mallID, long parkID, string plateNo, DateTime createTime)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= createTime.Date && x.CreateTime < createTime.AddDays(1).Date && x.PlateNo == plateNo);
            return (await GetListAsync(filter: filter)).GroupBy(n => n.OrderID).Count();
        }

        /// <summary>
        /// 新天地优惠/券/积分使用次数(用户维度)
        /// </summary>
        /// <returns></returns>
        public async Task<long> XtdUsedCountByUID(long mallID, long parkID, long uid, DateTime createTime, string identify)
        {
            if (string.IsNullOrWhiteSpace(identify))
            {
                var filter = Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= createTime.Date && x.CreateTime < createTime.AddDays(1).Date && x.UID == uid);
                return (await GetListAsync(filter: filter)).GroupBy(n => n.OrderID).Count();
            }
            else
            {
                var filter = Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= createTime.Date && x.CreateTime < createTime.AddDays(1).Date && x.UID == uid && x.Identify == identify);
                return (await GetListAsync(filter: filter)).GroupBy(n => n.OrderID).Count();
            }
        }

        /// <summary>
        /// 新天地优惠/券/积分使用记录
        /// </summary>
        /// <returns></returns>
        public async Task<List<DZDiscountUseInfo>> XtdUsedRecord(long mallID, long parkID, string plateNo, DateTime createTime)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ParkID == parkID && x.CreateTime >= createTime.Date && x.CreateTime < createTime.AddDays(1).Date && x.PlateNo == plateNo);
            return await GetListAsync(filter: filter);
        }
        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <returns></returns>
        public FilterDefinition<DZDiscountUseInfo> GetFilter(long mallID, long parkID, long uID, string createTime, string plateNo = "", int type = 0)
        {
            List<FilterDefinition<DZDiscountUseInfo>> filterList = new List<FilterDefinition<DZDiscountUseInfo>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID));
            if (uID > 0)
                filterList.Add(Filter.Where(x => x.UID == uID));
            if (!string.IsNullOrEmpty(plateNo))
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            if (parkID > 0)
                filterList.Add(Filter.Where(x => x.ParkID == parkID));
            filterList.Add(Filter.Where(x => x.CreateDate == createTime));
            if (type > 0)
                filterList.Add(Filter.Where(x => x.Type == type));
            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<long> RecordListByUserCount(long mallID, long parkId, long uid, long orderID = 0)
        {
            var filter = GetFilterByUidOrPlateNo(mallID, parkId, uid, "", orderID);
            return (await GetListAsync(filter: filter, readPreference: ReadPreference.Primary)).GroupBy(n => n.OrderID).Count();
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
        public async Task<List<DZDiscountUseInfo>> GetRecordList(long mallID, long parkId, long uid, string plateNo, long orderID = 0)
        {
            var filter = GetFilterByUidOrPlateNo(mallID, parkId, uid, plateNo, orderID);
            return await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), readPreference: ReadPreference.Primary);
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
        public FilterDefinition<DZDiscountUseInfo> GetFilterByUidOrPlateNo(long mallId, long parkId, long uid, string plateNo, long orderID = 0)
        {
            List<FilterDefinition<DZDiscountUseInfo>> filterList = new List<FilterDefinition<DZDiscountUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId));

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

            if (orderID > 0)
            {
                filterList.Add(Filter.Where(x => x.OrderID != orderID));
            }

            filterList.Add(Filter.Where(x => x.CreateTime >= DateTime.Now.Date && x.CreateTime < DateTime.Now.AddDays(1).Date));

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<List<DZDiscountUseInfo>> RecordListByMonth(long mallID, long parkId, string plateNo, DateTime startTime, DateTime endTime, long orderID = 0)
        {
            var filter = GetFilterByMonth(mallID, parkId, plateNo, startTime, endTime, orderID);
            return (await GetListAsync(filter: filter));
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
        public FilterDefinition<DZDiscountUseInfo> GetFilterByMonth(long mallId, long parkId, string plateNo, DateTime startTime, DateTime endTime, long orderID = 0)
        {
            List<FilterDefinition<DZDiscountUseInfo>> filterList = new List<FilterDefinition<DZDiscountUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId));

            if (!string.IsNullOrWhiteSpace(plateNo))
            {
                filterList.Add(Filter.Where(x => x.PlateNo == plateNo));
            }

            if (parkId > 0)
            {
                filterList.Add(Filter.Where(x => x.ParkID == parkId));
            }

            if (orderID > 0)
            {
                filterList.Add(Filter.Where(x => x.OrderID != orderID));
            }

            filterList.Add(Filter.Where(x => x.CreateTime >= startTime && x.CreateTime <= endTime));

            var filter = Filter.And(filterList);
            return filter;
        }


        #region 获取IGC用户当日使用优惠时间【1次一小时，IGC定制】
        /// <summary>
        /// 获取IGC用户当日使用优惠时间【1次一小时，IGC定制】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parkID">车场ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="createDate">查询日期</param>
        /// <returns></returns>
        public async Task<long> GetUserUseDiscountCount(long mallID, long parkID, long userID, string createDate)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UID, userID),
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.ParkID, parkID),
                                Filter.Eq(x => x.CreateDate, createDate),
                                Filter.Eq(x => x.Identify, "igc_custommade")
                );
            return await base.CountAsync(filter: filter);
        }
        #endregion
    }
}
