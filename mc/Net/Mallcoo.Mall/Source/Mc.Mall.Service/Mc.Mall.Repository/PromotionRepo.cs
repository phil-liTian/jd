using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    public class PromotionRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.Promotion, long>
    {
        public Task<List<Promotion>> GetPromotionList(long mallID, List<long> cardIDList)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion));
            filterList.Add(Filter.ElemMatch(t => t.RewardPlanList, v => cardIDList.Contains(v.CardVoucherID)));
            var filter = Filter.And(filterList);
            return GetListAsync(filter);
        }

        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="usedForType">活动还是优惠</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="Status">状态</param>
        /// <param name="StartTime">活动开始时间</param>
        /// <param name="EndTime">活动结束时间</param>
        /// <param name="Name">活动名称</param>
        /// <param name="ID">活动ID</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<Promotion>> GetList(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, string keyword = "", bool forConsume = false, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, keyword, forConsume);

            SortDefinition<Promotion> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
                case "Name":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.Name) : PromotionRepo.Sort.Ascending(t => t.Name);
                    break;
                case "StartTime":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.StartTime) : PromotionRepo.Sort.Ascending(t => t.StartTime);
                    break;
                case "PublishStartTime":
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.PublishStartTime) : PromotionRepo.Sort.Ascending(t => t.PublishStartTime);
                    break;
                default:
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
            }


            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        /// <summary>
        /// 活动列表页面分页查询
        /// </summary>
        /// <param name="usedForType">活动还是优惠</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="Status">状态</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <param name="PageIndex">页数</param>
        /// <param name="PageSize">数量</param>       
        /// <returns></returns>
        public Task<List<Promotion>> GetList(PromotionUsedForType usedForType, long mallID, Status? status, string keyword = "", bool forConsume = false, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            return GetList(usedForType, mallID, status, null, null, "", null,  keyword, forConsume, sf, sd, pageIndex, pageSize);
        }

        FilterDefinition<Promotion> GetListFilter(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, string keyword = "",bool forConsume=false)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.UsedForType, usedForType));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.StartTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.EndTime, endTime.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(name.ToLower())));
            }
            if (ID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, ID.Value));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                long keyID = 0;
                if (long.TryParse(keyword, out keyID))
                {
                    filterList.Add(Filter.Or(Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower())), Filter.Eq(x => x.ID, keyID)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => x.Name.ToLower().Contains(keyword.ToLower())));
                }
            }
            //是否用于核销，有效期内且需要报名的活动
            if (forConsume)
            {
                DateTime now = DateTime.Now;
                filterList.Add(Filter.Eq(x => x.IsNeedSign, true));
                filterList.Add(Filter.Lte(x => x.StartTime, now));
                filterList.Add(Filter.Gte(x => x.EndTime, now));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 根据ID集合获取对应的Promotion优惠ID集合
        /// 即将开始和进行中的优惠都在可取范围
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<long>> GetPIDList(List<long> IDList, PromotionUsedForType promotionUsedForType)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.UsedForType, promotionUsedForType));
            filterList.Add(Filter.In(x => x.ID, IDList));
            //过滤不在列表中展示的数据
            filterList.Add(Filter.Eq(x => x.NotShowInList, false));
            //过滤掉过期的优惠
            filterList.Add(Filter.Gte(x => x.EndTime, DateTime.Now));
            var filter = Filter.And(filterList);
            var result = await GetListAsync(filter: filter);

            List<long> pidList = null;
            if (result == null)
            {
                pidList = new List<long>();
            }
            else
            {
                pidList = result.Select(x => x.ID).ToList();
            }
            return pidList;
        }


        public async Task<List<long>> GetPromotionList(long mallId)
        {
            var filter = Filter.Eq(nameof(Promotion.MallID), mallId)
                       & Filter.Eq(nameof(Promotion.UsedForType), PromotionUsedForType.Activity)
                       & Filter.Eq(nameof(Promotion.IsAudit), true)
                       & Filter.Gt(nameof(Promotion.EndTime), DateTime.Now);

            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return list.Select(o => o.ID).ToList();
            }
            else
            {
                return new List<long>();
            }

        }
    }
}
