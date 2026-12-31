using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum.SCActivity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    /// <summary>
    /// 电商补差 仓储
    /// </summary>
    public class SCActivityRepository : ShoppingMallBaseLogRepository_Mongo<SCActivity, long>
    {
        private FilterDefinition<SCActivity> GetFilter(long mallId, RefType refType, DateTime? activityStartDate, DateTime? activityEndDate, bool? isOnline)
        {
            var filterList = new List<FilterDefinition<SCActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallId && x.RefType == refType && x.Status == Status.Normal));

            #region 补差活动有效期时间过滤

            if (activityStartDate.HasValue) {
                filterList.Add(Filter.Where(t => t.ActivityEndTime >= activityStartDate.Value));
            }

            if (activityEndDate.HasValue) {
                var activityEndTime = activityEndDate.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Where(t => t.ActivityStartTime > activityEndTime));
            }

            //if (activityStartDate.HasValue && activityEndDate.HasValue == false)
            //{
            //    filterList.Add(Filter.Where(t => t.ActivityStartTime <= activityStartDate.Value && t.ActivityEndTime >= activityStartDate.Value));
            //}

            //else if (activityStartDate.HasValue == false && activityEndDate.HasValue)
            //{
            //    var activityEndTime = activityEndDate.Value.AddDays(1).AddSeconds(-1);

            //    filterList.Add(Filter.Where(t => t.ActivityStartTime <= activityEndTime && t.ActivityEndTime >= activityEndTime));
            //} 
            //else if (activityStartDate.HasValue && activityEndDate.HasValue)
            //{
            //    var activityEndTime = activityEndDate.Value.AddDays(1).AddSeconds(-1);

            //    filterList.Add(Filter.Where(t => (t.ActivityStartTime <= activityStartDate.Value && t.ActivityEndTime >= activityStartDate.Value)
            //        || (t.ActivityStartTime <= activityEndTime && t.ActivityEndTime >= activityEndTime)
            //        || (t.ActivityStartTime <= activityStartDate.Value && t.ActivityEndTime >= activityEndTime)
            //        ));
            //}

            #endregion

            #region 上下线状态过滤

            if (isOnline.HasValue)
            {
                filterList.Add(Filter.Where(t => t.IsOnline == isOnline.Value));
            }

            #endregion

            var filter = Filter.And(filterList);
            return filter;
        }

        public List<SCActivity> GetList(long mallId, RefType refType, DateTime? activityStartDate, DateTime? activityEndDate, bool? isOnline, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, refType, activityStartDate, activityEndDate, isOnline);
            return this.GetPageList(filter, pageIndex, pageSize, Sort.Descending(o => o.ID));
        }

        public int GetCount(long mallId, RefType refType, DateTime? activityStartDate, DateTime? activityEndDate, bool? isOnline)
        {
            var filter = GetFilter(mallId, refType, activityStartDate, activityEndDate, isOnline);
            return (int)this.Count(filter);
        }

        /// <summary>
        /// 获取单商场下，同RefType类型，同RefID， 存在交叉时间段的补差活动
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="mallID"></param>
        /// <param name="refType"></param>
        /// <param name="refID"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<SCActivity> GetDuplicateActivity(long ID, long mallID, RefType refType, long refID, DateTime beginTime, DateTime endTime)
        {
            var filterList = new List<FilterDefinition<SCActivity>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID && x.RefType == refType && x.RefID == refID && x.Status == Status.Normal));
            if (ID > 0)
            {
                filterList.Add(Filter.Where(t => t.ID != ID));
            }
            filterList.Add(Filter.Where(t => (t.ActivityStartTime <= beginTime && t.ActivityEndTime >= beginTime)
                                         || (t.ActivityStartTime <= endTime && t.ActivityEndTime >= endTime)));

            var filter = Filter.And(filterList);

            return GetList(filter);
        }

        /// <summary>
        /// 修改实体信息
        /// </summary>
        /// <param name="entity"></param>
        public void UpdateEntity(SCActivity entity)
        {
            var update = Update
                .Set(x => x.RefType, entity.RefType)
                .Set(x => x.RefID, entity.RefID)
                .Set(x => x.ActivityStartTime, entity.ActivityStartTime)
                .Set(x => x.ActivityEndTime, entity.ActivityEndTime)
                .Set(x => x.SCRateType, entity.SCRateType)
                .Set(x => x.Updator, entity.Updator)
                .Set(x => x.UpdatorID, entity.UpdatorID)
                .Set(x => x.UpdateTime, entity.UpdateTime);
            if (entity.SCRateType == SCRateType.ByMall)
            {
                update = update.Set(x => x.SCMallRate, entity.SCMallRate);
            }
            else if (entity.SCRateType == SCRateType.ByShop)
            {
                update = update.Set(x => x.SCShopRateList, entity.SCShopRateList);
            }
            else if (entity.SCRateType == SCRateType.BySku)
            {
                update = update.Set(x => x.SCSkuRateList, entity.SCSkuRateList);
            } else if (entity.SCRateType == SCRateType.ByShopAndSku) {
                update = update.Set(x => x.SCShopRateList, entity.SCShopRateList)
                    .Set(x => x.SCSkuRateList, entity.SCSkuRateList);
            }

            this.FindOneAndUpdate(x => x.ID == entity.ID, update);
        }
    }
}
