using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 活动、优惠 列表
    /// </summary>
    public class PromotionRepo : MallSPBaseRepository_Mongo<Promotion, long>
    {
        /// <summary>
        /// 活动、优惠 列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="type">类型(活动、优惠)</param>
        /// <param name="CategoryID">一级分类ID</param>
        /// <param name="SubCategoryID">二级分类ID</param>
        /// <param name="orderField">排序字段(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;)</param>
        /// <param name="pageIndex">页数</param>
        /// <param name="pageSize">数量</param>
        /// <param name="timeType">活动时间：0：全部时间，1：今天 2：明天 3：后台 4：本周六 5：本周日 6：日期区间</param>
        /// <param name="isNeedSign">是否需要报名</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetList(long mallID, PromotionUsedForType type, long? shopID, long? categoryID, long? subCategoryID, int? orderField = 1, int pageIndex = 1, int pageSize = 10, int timeType = 0, bool? isNeedSign = null, int dataType = 0,DateTime? startDate=null,DateTime? endDate=null)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(nameof(Promotion.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Promotion.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(Promotion.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(Promotion.NotShowInList), false));
            var now = DateTime.Now;

            if (shopID.HasValue && shopID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.ID), shopID.Value));
            }
            //一级分类
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.CategoryID), categoryID));
            }
            //二级分类
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.SubCategoryID), subCategoryID));
            }

            //设置报名状态
            if (isNeedSign != null)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.IsNeedSign), Convert.ToBoolean(isNeedSign)));
            }

            if (dataType == 1)
            {
               // filterList.Add(Filter.Lt(nameof(Promotion.EndTime), DateTime.Now));
                filterList.Add(Filter.Or(
                        Filter.And(Filter.Where(x => x.EndTime < now && x.ShowStartTime == null)),
                        Filter.Where(o => o.EndTime < now && o.ShowStartTime <= now && o.ShowEndTime >= now && o.ShowStartTime != null)
                    ));
            }
            else
            {
                // filterList.Add(Filter.Gt(nameof(Promotion.EndTime), DateTime.Now));
                //   filterList.Add(Filter.And(Filter.Where(x=>x.EndTime> DateTime.Now && x.ShowStartTime==null)));

                   filterList.Add(Filter.Or(
                        Filter.And(Filter.Where(x => x.EndTime > now && x.ShowStartTime == null)),
                        Filter.Where(o => o.EndTime> now && o.ShowStartTime <= now && o.ShowEndTime >= now && o.ShowStartTime != null)
                    ));
            }

            #region 设置活动时间

            #region 原来逻辑 是以当前日期零时计算，导致问题筛选明天的活动其实是查询的今天的
            //if (timeType != 0 && type == PromotionUsedForType.Activity)
            //{
            //    var date = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");
            //    switch (timeType)
            //    {
            //        case 2:
            //            date = date.AddDays(1);
            //            break;
            //        case 3:
            //            date = date.AddDays(2);
            //            break;
            //        case 4:
            //            date = GetSundayDate(date, 6);
            //            break;
            //        case 5:
            //            date = GetSundayDate(date, 7);
            //            break;
            //    }

            //    filterList.Add(Filter.And(Filter.Lte(nameof(Promotion.StartTime), date), Filter.Gte(nameof(Promotion.EndTime), date)));
            //}
            #endregion

            #region 今天的以当前时间计算其他的按开始时间小于选择天的23:59:59结束时间大于选择时间的00:00:00 计算
            if (timeType != 0 && type == PromotionUsedForType.Activity)
            {
                var date1 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00");
                var date = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59");
                switch (timeType)
                {
                    case 2:
                        date1 = Convert.ToDateTime(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + " 00:00:00");
                        date = Convert.ToDateTime(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + " 23:59:59");
                        break;
                    case 3:
                        date1 = Convert.ToDateTime(DateTime.Now.AddDays(2).ToString("yyyy-MM-dd") + " 00:00:00");
                        date = Convert.ToDateTime(DateTime.Now.AddDays(2).ToString("yyyy-MM-dd") + " 23:59:59");
                        break;
                    case 4:
                        date1 = GetSundayDate(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00"), 6);
                        date = GetSundayDate(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59"), 6);
                        break;
                    case 5:
                        date1 = GetSundayDate(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 00:00:00"), 7);
                        date = GetSundayDate(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59"), 7);
                        break;
                }
                if (timeType == 6)
                {
                    if (startDate != null && startDate.Value > DateTime.MinValue)
                    {
                        filterList.Add(Filter.Lte(nameof(Promotion.StartTime), Convert.ToDateTime(startDate.Value.ToString("yyyy-MM-dd") + " 23:59:59")));
                    }
                    if (endDate != null && endDate.Value > DateTime.MinValue)
                    {
                        filterList.Add(Filter.Gte(nameof(Promotion.EndTime), endDate.Value));
                    }
                }
                else
                {
                    filterList.Add(Filter.And(Filter.Lte(nameof(Promotion.StartTime), date), Filter.Gte(nameof(Promotion.EndTime), date1)));
                }
            }
            #endregion

            #endregion

            #region 设置排序

            //排序
            var sortBy = Sort.Descending(x => x.ID);
            switch (orderField)
            {
                case 1:
                    //默认选择权重排序（权重相同时按照活动开始时间升序排列）
                    sortBy = Sort.Descending(x => x.Rank).Ascending(x => x.StartTime);
                    break;
                case 2://开始时间升序
                    sortBy = Sort.Ascending(x => x.StartTime);
                    break;
                case 3://开始时间降序
                    sortBy = Sort.Descending(x => x.StartTime);
                    break;
                case 4: //结束时间升序
                    sortBy = Sort.Ascending(x => x.EndTime);
                    break;
                case 5://结束时间降序
                    sortBy = Sort.Descending(x => x.EndTime);
                    break;
            }

            #endregion
            
            var filter = Filter.And(filterList);

            var projection = Projection.Exclude(nameof(Promotion.ArticleList))
                .Exclude(nameof(Promotion.Article))
                .Exclude(nameof(Promotion.MemberLimit))
                .Exclude(nameof(Promotion.RewardPlanList))
                .Exclude(nameof(Promotion.WeixinRelay));

            //var projection = Projection.Include(nameof(Promotion.ID))
            //                   .Include(nameof(Promotion.MallID))
            //                   .Include(nameof(Promotion.Name))
            //                   .Include(nameof(Promotion.SubTitle))
            //                   .Include(nameof(Promotion.StartTime))
            //                   .Include(nameof(Promotion.EndTime))
            //                   .Include(nameof(Promotion.IsNeedSign))
            //                   .Include(nameof(Promotion.SignStartTime))
            //                   .Include(nameof(Promotion.SignEndTime))
            //                   .Include(nameof(Promotion.WeixinRelay))
            //                   .Include(nameof(Promotion.CanWeixinShare))
            //                   .Include(nameof(Promotion.PhotoForList))
            //                   .Include(nameof(Promotion.Photo))
            //                   .Include(nameof(Promotion.IsNeedCardType))
            //                   .Include(nameof(Promotion.MallCardTypeIDList))
            //                   .Include(nameof(Promotion.MallCardTypeName))
            //                   .Include(nameof(Promotion.Pact))
            //                   .Include(nameof(Promotion.TotalCountLimit));


            var list = await GetListAsync(filter: filter, projection: projection, sort: sortBy, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return list;
        }

        #region 取得本周星期几是哪一天

        /// <summary> 
        /// 取得本周星期几是哪一天
        /// </summary> 
        /// <param name="someDate">该周中任意一天</param> 
        /// <param name="day">星期几(1-7)</param> 
        /// <returns>返回礼拜日日期，后面的具体时、分、秒和传入值相等</returns> 
        private static DateTime GetSundayDate(DateTime someDate, int day)
        {
            int i = someDate.DayOfWeek - DayOfWeek.Sunday;
            if (i != 0) i = day - i;// 因为枚举原因，Sunday排在最前，相减间隔要被7减。 
            TimeSpan ts = new TimeSpan(i, 0, 0, 0);
            return someDate.Add(ts);
        }

        #endregion

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Promotion> Get(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(Promotion.ID), id), Filter.Eq(nameof(Promotion.Status), Status.Normal));
            return GetAsync(filter: filter);
        }


        /// <summary>
        /// 获取包含卡券规则ID的优惠列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardIDList"></param>
        /// <returns></returns>
        public Task<List<Promotion>> GetPromotionList(long mallID, List<long> cardIDList, int dataType)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion));
            if (dataType == 1)
            {
                filterList.Add(Filter.Lt(nameof(Promotion.EndTime), DateTime.Now));
            }
            else
            {
                filterList.Add(Filter.Gt(nameof(Promotion.EndTime), DateTime.Now));
            }
            filterList.Add(Filter.ElemMatch(t => t.RewardPlanList, v => cardIDList.Contains(v.CardVoucherID)));
            var filter = Filter.And(filterList);
            return GetListAsync(filter);
        }

        /// <summary>
        /// 根据ID集合获取对应的Promotion优惠集合
        /// 即将开始和进行中的优惠都在可取范围
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="IDList"></param>
        /// <param name="promotionUsedForType"></param>
        /// <param name="categoryName">一级分类名称（可选，精确匹配）</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetPromotionList(long mallID, List<long> IDList, PromotionUsedForType promotionUsedForType, string? categoryName = null)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.UsedForType, promotionUsedForType));
            filterList.Add(Filter.In(x => x.ID, IDList));
            //按一级分类名称精确筛选（客户定制）
            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                filterList.Add(Filter.Eq(x => x.CategoryName, categoryName));
            }
            //过滤掉不在列表中展示
            filterList.Add(Filter.Eq(x => x.NotShowInList, false));
            //过滤掉过期的与未开始的
            filterList.Add(Filter.Lt(x => x.StartTime, DateTime.Now));
            filterList.Add(Filter.Gt(x => x.EndTime, DateTime.Now));
            var filter = Filter.And(filterList);
            //排序
            var sortBy = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime);
            //指定列
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.StartTime).Include(x => x.EndTime)
                .Include(x => x.Photo).Include(x => x.PhotoForList);

            return await GetListAsync(filter: filter, sort: sortBy, projection: projection);
        }
    }
}
