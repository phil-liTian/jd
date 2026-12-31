using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Point;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Point
{
    public class PointDeductionRecordRepo : CustomBaseRepository_Mongo<PointDeductionRecord, long>
    {

        public async Task Save(PointDeductionRecord entity, DateTime? time = null)
        {
            if (time.HasValue == false)
            {
                time = DateTime.Now;
            }
            if (entity.ID == 0)
            {
                entity.CreateTime = time.Value;
                await InsertAsync(entity);
            }
            else
            {
                entity.UpdateTime = time.Value;
                await UpdateOneAsync(o => o.ID == entity.ID, entity);
            }
        }

        private FilterDefinition<PointDeductionRecord> BuildFilter(long mallId, long ruleId, long? uid = null, long? shopId = null, bool? isReturn = null)
        {
            DateTime startDate = DateTime.Now.Date;
            DateTime endDate = DateTime.Now.Date.AddDays(1);
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Eq(o => o.RuleID, ruleId), Filter.Eq(o => o.UID, uid), Filter.Gte(o => o.CreateTime, startDate), Filter.Lt(o => o.CreateTime, endDate));
            if (isReturn.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsReturn, isReturn.Value));
            }
            if (uid.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.UID, uid.Value));
            }
            if (shopId.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.ShopID, shopId.Value));
            }
            return filter;
        }
        /// <summary>
        /// 获取当天的抵扣订单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ruleId"></param>
        /// <param name="isReturn"></param>
        /// <returns></returns>
        public async Task<List<PointDeductionRecord>> TodayOrderList(long mallId, long ruleId, long? uid = null, long? shopId = null, bool? isReturn = null)
        {
            var filter = BuildFilter(mallId, ruleId, uid, shopId, isReturn);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 获取当天的抵扣订单数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task<long> TodayCount(long mallId, long ruleId, long? uid = null, long? shopId = null, bool? isReturn = null)
        {
            var filter = BuildFilter(mallId, ruleId, uid, shopId, isReturn);
            return await CountAsync(filter);
        }

        /// <summary>
        /// 获取当天的抵扣金额数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        public async Task<double> TodayDeductionAmountCount(long mallId, long ruleId, long? uid = null, long? shopId = null, bool? isReturn = null)
        {
            var orderList = await TodayOrderList(mallId, ruleId, uid, shopId, isReturn);
            if (orderList != null && orderList.Count > 0)
            {
                return orderList.Sum(o => o.DeductionAmount);
            }
            return 0;
        }
    }
}
