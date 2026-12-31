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
        /// <param name="timeType">活动时间：0：全部时间，1：今天 2：明天 3：后台 4：本周六 5：本周日</param>
        /// <param name="isNeedSign">是否需要报名</param>
        /// <param name="key">关键字查询.目前匹配：活动名称</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetList(long mallID, PromotionUsedForType type, long? shopID, long? categoryID, long? subCategoryID, 
            int? orderField = 1, int pageIndex = 1, int pageSize = 10, int timeType = 0, bool? isNeedSign = null, int dataType = 0, 
            DateTime? startDate = null, DateTime? endDate = null, string key = null,List<long> categoryIdList = null,List<long> subCategoryIdList=null)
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
            if (type== PromotionUsedForType.Activity && isNeedSign.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.IsNeedSign), isNeedSign.Value));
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
                     Filter.Where(o => o.EndTime > now && o.ShowStartTime <= now && o.ShowEndTime >= now && o.ShowStartTime != null)
                 ));
            }

            #region 设置活动时间

            #region 原来逻辑  由于是取的当前时间的零时零点零分 所以导致查询的是前一天的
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
                        filterList.Add(Filter.Lte(nameof(Promotion.StartTime), Convert.ToDateTime(endDate.Value.ToString("yyyy-MM-dd") + " 23:59:59")));
                    }
                    if (endDate != null && endDate.Value > DateTime.MinValue)
                    {
                        filterList.Add(Filter.Gte(nameof(Promotion.EndTime), startDate.Value));
                    }
                }
                else
                {
                    filterList.Add(Filter.And(Filter.Lte(nameof(Promotion.StartTime), date), Filter.Gte(nameof(Promotion.EndTime), date1)));
                }
            }
            #endregion

            #endregion

            #region 活动名称模糊匹配查询
            if (!string.IsNullOrWhiteSpace(key))
            {
                //filterList.Add(Filter.Where(t => t.Name.ToLower().Contains(key.ToLower())));
                filterList.Add(Filter.Where(t => t.Name.ToLower().Contains(key.ToLower()) || t.SubTitle.ToLower().Contains(key.ToLower())));
            }
            #endregion

            #region 设置排序

            //排序
            var sortBy = Sort.Descending(x => x.ID);
            switch (orderField)
            {
                case 1:
                    //默认选择权重排序（权重相同时按照活动开始时间升序排列）
                    sortBy = Sort.Descending(x => x.Rank).Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 2://开始时间升序
                    sortBy = Sort.Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 3://开始时间降序
                    sortBy = Sort.Descending(x => x.StartTime).Descending(x => x.ID);
                    break;
                case 4: //结束时间升序
                    sortBy = Sort.Ascending(x => x.EndTime).Ascending(x => x.ID);
                    break;
                case 5://结束时间降序
                    sortBy = Sort.Descending(x => x.EndTime).Descending(x => x.ID);
                    break;
                case 6://权重倒序
                    sortBy = Sort.Descending(x => x.Rank).Descending(x => x.ID);
                    break;
                case 7://发布时间倒序-->改为创建时间倒序
                    sortBy = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
                    break;
            }

            #endregion

            var filter = Filter.And(filterList);

            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
            }
            var projection = Projection.Exclude(nameof(Promotion.ArticleList))
                .Exclude(nameof(Promotion.Article))
                .Exclude(nameof(Promotion.MemberLimit))
                //.Exclude(nameof(Promotion.RewardPlanList))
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
        /// 通过ID查询,返回部分字段
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Promotion> GetPromotionByIDIncludeField(long id)
        {
            var filter = Filter.Eq(nameof(Promotion.ID), id);
            var projection = Projection.Include(nameof(Promotion.ID))
                                       .Include(nameof(Promotion.MallID))
                                       .Include(nameof(Promotion.UsedForType))
                                       .Include(nameof(Promotion.RewardPlanList))
                                       .Include(nameof(Promotion.IsShowLeftCouponCount))
                                       .Include(nameof(Promotion.CouponSysType));
            return await base.GetAsync(filter: filter, projection: projection);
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
        /// <returns></returns>
        public async Task<List<Promotion>> GetPromotionList(long mallID, List<long> IDList, PromotionUsedForType promotionUsedForType)
        {
            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.UsedForType, promotionUsedForType));
            filterList.Add(Filter.In(x => x.ID, IDList));
            //过滤掉不在列表中展示
            filterList.Add(Filter.Eq(x => x.NotShowInList, false));
            //过滤掉过期的优惠
            filterList.Add(Filter.Gte(x => x.EndTime, DateTime.Now));
            var filter = Filter.And(filterList);
            //排序
            var sortBy = Sort.Descending(x => x.Rank).Descending(x => x.CreateTime);
            //指定列
            var projection = Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.StartTime).Include(x => x.EndTime)
                .Include(x => x.Photo).Include(x => x.PhotoForList).Include(x=>x.CategoryID).Include(x => x.CategoryName).Include(x => x.SubCategoryID).Include(x => x.SubCategoryName);

            return await GetListAsync(filter: filter, sort: sortBy, projection: projection);
        }


        #region  新增方法




        #endregion


        #region 根据活动ID集合查询数据
        /// <summary>
        /// 根据活动ID集合查询数据
        /// </summary>
        /// <param name="idList">ID集合</param>
        /// <returns></returns>
        public Task<List<Promotion>> GetPromotionListByIDList(List<long> idList)
        {
            var filter = Filter.In(nameof(Promotion.ID), idList);
            return base.GetListAsync(filter: filter);
        }

        #endregion

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Task<Promotion> GetPromotionByID(long id, long mallId)
        {
            var filter = Filter.Eq(nameof(Promotion.ID), id) & Filter.Eq(nameof(Promotion.MallID), mallId);
            return base.GetAsync(filter: filter);
        }

        #endregion


        #region 查询时间段类的有效且在活动列表中的活动
        /// <summary>
        /// 查询时间段类的有效且在活动列表中的活动
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="promotionUsedForType">查询类型</param>
        /// <param name="categoryID">一级分类</param>
        /// <param name="subCategoryID">二级分类</param>
        /// <param name="isNotShowInList">是否不在列表中展示【True:查询不在列表中展示的数据；False:查询在列表中展示的数据】</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetActivityListByCondition(long mallId, PromotionUsedForType promotionUsedForType, long? categoryID, long? subCategoryID, bool? isNotShowInList,DateTime startTime,DateTime endTime)
        {
            var filter =Filter.And(Filter.Eq(nameof(Promotion.MallID),mallId),
                                   Filter.Eq(nameof(Promotion.UsedForType), promotionUsedForType),
                                   Filter.Eq(nameof(Promotion.Status),Status.Normal));
            if(isNotShowInList.HasValue)
            {
                //isNotShowInList【true:不在列表中展示，那么需返回在列表中展示的数据】
                filter = Filter.And(filter, Filter.Eq(nameof(Promotion.NotShowInList), isNotShowInList.Value));
            }

            //一级分类
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter=Filter.And(filter,Filter.Eq(nameof(Promotion.CategoryID), categoryID));
            }
            //二级分类
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(filter,Filter.Eq(nameof(Promotion.SubCategoryID), subCategoryID));
            }

            #region 日期判断
            filter = Filter.And(filter,
                     Filter.Where(x => (x.StartTime < startTime && x.EndTime > startTime)  // 活动开始日期小于传入的开始日期且活动结束日期大于开始传入的开始日期
                                    || (x.StartTime >= startTime && x.EndTime <= endTime)  // 活动开始日期大于等于传入的开始日期且活动借宿日期小于等于传入的结束日期
                                    || (x.StartTime < endTime && x.EndTime > endTime)      // 活动开始日期小于传入的结束日期且活动结束日期大于传入的结束日期
                                    || (x.StartTime < startTime && x.EndTime > endTime))   // 活动开始日期小于传入的开始日期且活动结束日期大于传入的结束日期
                   );
            #endregion


            var projection = Projection.Include(nameof(Promotion.ID)).Include(x=>x.MallID).Include(x=>x.StartTime).Include(x=>x.EndTime).Include(x=>x.SessionType);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询活动数据
        /// <summary>
        /// 查询活动数据
        /// </summary>
        /// <param name="id">活动ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public Task<Promotion> GetPromotionData(long id,long mallId)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.ID,id),
                               Filter.Eq(x => x.MallID,mallId)
                );
            var projection = Projection.Include(x => x.IsNeedSign)
                                       .Include(x => x.IsNeedFee)
                                       .Include(x => x.IsSupportRefund)
                                       .Include(x => x.RefundDateType)
                                       .Include(x => x.CountDownHour)
                                       .Include(x => x.IsRefundAudit)
                                       .Include(x => x.IsAutomaticAudit);
            return base.GetAsync(filter: filter, projection: projection);
        }
        #endregion


        #region 根据分类查询数据
        /// <summary>
        /// 根据分类查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="subCategoryID">二级分类</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetActivityByCategoryID(long mallID,long categoryID,long? subCategoryID=null)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.CategoryID,categoryID)
                    );
            if(subCategoryID.HasValue && subCategoryID.Value >0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID,subCategoryID.Value)
                    );
            }
            var projection = Projection.Include(x => x.ID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region IFS定制
        /// <summary>
        /// IFS定制
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="usedForType">用途</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="subCategoryID">二级分类ID</param>
        /// <param name="dataType">数据类型【1、即将开始；2、进行中；】</param>
        /// <param name="orderField">排序字段(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;)</param>
        /// <param name="timeType">活动时间：0：全部时间，1：今天 2：明天 3：后台 4：本周六 5：本周日,6:时间段</param>
        /// <param name="isNeddSign">是否需要报名</param>
        /// <param name="startDate">开始日期</param>
        /// <param name="endDate">结束日期</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetIFSActivityList(long mallID, PromotionUsedForType usedForType, long? categoryID,
               long? subCategoryID,int dataType,int orderField,int timeType,bool? isNeddSign, DateTime? startDate,
               DateTime? endDate, int pageIndex=1,int pageSize=10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, usedForType),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.NotShowInList,false)
                );

            if (categoryID.HasValue && categoryID.Value>0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, categoryID.Value)
                    ) ;
            }
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID.Value)
                    );
            }
            if(dataType == 1)
            {
                // 即将开始
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.StartTime > DateTime.Now)
                    );

            }else if(dataType ==2)
            {
                // 进行中
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.StartTime < DateTime.Now && x.IsNeedSign==false || (x.IsNeedSign && x.StartTime < DateTime.Now && x.SignStartTime < DateTime.Now && x.SignEndTime > DateTime.Now)),
                                Filter.Gte(x => x.EndTime, DateTime.Now)
                    ) ;
            }
            #region 今天的以当前时间计算其他的按开始时间小于选择天的23:59:59结束时间大于选择时间的00:00:00 计算
            if (timeType != 0)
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
                    if (startDate != null && startDate.HasValue)
                    {
                        filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.StartTime, Convert.ToDateTime(endDate.Value.ToString("yyyy-MM-dd") + " 23:59:59"))
                            ) ;
                    }
                    if (endDate != null && endDate.HasValue)
                    {
                        filter = Filter.And(
                                        filter,
                                        Filter.Gte(x => x.EndTime, startDate.Value)
                            );
                    }
                }
                else
                {
                    filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.StartTime, date),
                                        Filter.Gte(x => x.EndTime,date1)
                            );
                }
            }
            #endregion
            if(isNeddSign.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.IsNeedSign,isNeddSign.Value)
                    );
            }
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
                case 6://权重倒序
                    sortBy = Sort.Descending(x => x.Rank);
                    break;
                case 7://发布时间倒序-->改为创建时间倒序
                    sortBy = Sort.Descending(x => x.CreateTime);
                    break;
            }
            #endregion

            #region 返回字段
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.Name)
                                       .Include(x => x.MallID)
                                       .Include(x => x.CategoryID)
                                       .Include(x => x.CategoryName)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.Photo)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.SignEndTime)
                                       .Include(x => x.SignStartTime)
                                       .Include(x => x.Version)
                                       .Include(x => x.IsHideSignCount);
            #endregion

            return await base.GetListAsync(filter: filter, projection: projection, sort: sortBy, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        #endregion

        #region IFS优惠列表定制
        /// <summary>
        /// IFS优惠列表定制
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="subCategoryID">二级分类ID</param>
        /// <param name="orderField">排序字段(1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;)</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetIFSPromotionList(long mallID,long? categoryID,
               long? subCategoryID, int orderField, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion)
                );
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, categoryID.Value)
                    );
            }
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID.Value)
                    );
            }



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
                case 6://权重倒序
                    sortBy = Sort.Descending(x => x.Rank);
                    break;
                case 7://发布时间倒序-->改为创建时间倒序
                    sortBy = Sort.Descending(x => x.CreateTime);
                    break;
            }
            #endregion

            #region 返回字段
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.Name)
                                       .Include(x => x.Photo)
                                       .Include(x => x.MallID)
                                       .Include(x => x.CategoryID)
                                       .Include(x => x.CategoryName)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.RewardPlanList);
            #endregion

            return await base.GetListAsync(filter: filter, projection: projection, sort: sortBy, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
        #endregion

        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Promotion> GetActivity(long id)
        {
            return GetAsync(t => t.ID == id && t.UsedForType == PromotionUsedForType.Activity);
        }

        public Task<Promotion> GetActivityById(long id)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID,id),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity)
                );
            var projection = Projection.Include(x => x.MallName);
            return base.GetAsync(filter: filter, projection: projection);
        }

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Promotion> GetByID(long id,long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.MallID, mallID)
                );
            var projection = Projection.Exclude(nameof(Promotion.ArticleList))
                .Exclude(nameof(Promotion.Article))
                .Exclude(nameof(Promotion.MemberLimit))
                .Exclude(nameof(Promotion.RewardPlanList))
                .Exclude(nameof(Promotion.WeixinRelay));

            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion
    }
}
