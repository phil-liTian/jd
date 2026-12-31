using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;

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
        /// <param name="key">关键字查询，匹配活动名称或副标题</param>
        /// <param name="actSelLabel">活动筛选标签，不传或空白时不限制标签</param>
        /// <param name="allowedUserIdentities">当前会员可查看的用户身份；为 null 时不做身份过滤</param>
        /// <param name="userIdentity">选中的用户身份，不传或空白时返回公开活动及身份匹配的活动</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetList(long mallID, PromotionUsedForType type, long? shopID, long? categoryID, long? subCategoryID, 
            int? orderField = 1, int pageIndex = 1, int pageSize = 10, int timeType = 0, bool? isNeedSign = null, int dataType = 0, 
            DateTime? startDate = null, DateTime? endDate = null, string key = null,List<long> categoryIdList = null,List<long> subCategoryIdList=null, string actSelLabel = null,
            IReadOnlyCollection<string>? allowedUserIdentities = null, string userIdentity = null)
        {
            if (allowedUserIdentities != null && !string.IsNullOrWhiteSpace(userIdentity) &&
                !allowedUserIdentities.Contains(userIdentity, StringComparer.Ordinal))
            {
                return new List<Promotion>();
            }

            List<FilterDefinition<Promotion>> filterList = new List<FilterDefinition<Promotion>>();
            filterList.Add(Filter.Eq(nameof(Promotion.MallID), mallID));
            filterList.Add(Filter.Eq(nameof(Promotion.UsedForType), type));
            filterList.Add(Filter.Eq(nameof(Promotion.Status), Status.Normal));
            filterList.Add(Filter.Eq(nameof(Promotion.NotShowInList), false));
            if (allowedUserIdentities != null && string.IsNullOrWhiteSpace(userIdentity))
            {
                filterList.Add(BuildXgzdActivityAccessFilter(allowedUserIdentities));
            }
            var now = DateTime.Now;

            if (shopID.HasValue && shopID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(Promotion.ShopID), shopID.Value));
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
                    /*if (startDate != null && startDate.Value > DateTime.MinValue)
                    {
                        filterList.Add(Filter.Gte(nameof(Promotion.StartTime), startDate.Value));
                    }
                    if (endDate != null && endDate.Value > DateTime.MinValue)
                    {
                        filterList.Add(Filter.Lte(nameof(Promotion.EndTime), Convert.ToDateTime(endDate.Value.ToString("yyyy-MM-dd") + " 23:59:59")));
                    }*/
                    if(startDate != null && endDate != null && startDate.HasValue && endDate.HasValue && startDate.Value > DateTime.MinValue && endDate.Value > DateTime.MinValue)
                    {
                        var _endDateTime = Convert.ToDateTime(endDate.Value.ToString("yyyy-MM-dd") + " 23:59:59");
                        filterList.Add(
                                    Filter.Where(x => (x.StartTime <= startDate.Value && x.EndTime > startDate.Value) || (x.StartTime > startDate.Value && x.StartTime <= _endDateTime))
                            ) ;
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

            if (!string.IsNullOrWhiteSpace(actSelLabel))
            {
                filterList.Add(Filter.Where(x => x.ActFilterList != null && x.ActFilterList.Any(f => f.Title == actSelLabel)));
            }
            // 选中具体身份 Tab 时，查询包含该身份的活动
            if (!string.IsNullOrWhiteSpace(userIdentity))
            {
                filterList.Add(Filter.Where(x => x.UserIdentityList != null && x.UserIdentityList.Contains(userIdentity)));
            }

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
               // .Exclude(nameof(Promotion.MemberLimit))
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

        public Task<List<ActivityLabelSummary>> GetXgzdLabelSummaries(long mallId)
        {
            return Database.GetCollection<ActivityLabelSummary>(ActivityLabelSummary.CollectionName)
                .WithReadPreference(ReadPreference.Primary)
                .Find(x => x.MallID == mallId)
                .ToListAsync();
        }

        private static FilterDefinition<Promotion> BuildXgzdActivityAccessFilter(IReadOnlyCollection<string> allowedUserIdentities)
        {
            const string titlePath = nameof(Promotion.UserIdentityList);
            // 数组未配置、为空或只有空白值的公开活动公开展示。
            FilterDefinition<Promotion> publicActivity = new BsonDocument("$nor", new BsonArray
            {
                new BsonDocument(titlePath, new BsonRegularExpression(@"\S"))
            });
            return allowedUserIdentities.Count == 0 ? publicActivity : Filter.Or(publicActivity, Filter.In(titlePath, allowedUserIdentities));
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

        #region 根据活动ID集合分页查询状态正常的活动（收藏列表使用）
        /// <summary>
        /// 根据活动ID集合分页查询状态正常的活动，按_id倒序
        /// </summary>
        /// <param name="idList">活动ID集合</param>
        /// <param name="pageIndex">页码（从1开始）</param>
        /// <param name="pageSize">每页数量</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetFavoriteActivityList(List<long> idList, int pageIndex, int pageSize)
        {
            var filter = Filter.And(
                Filter.In(nameof(Promotion.ID), idList),
                Filter.Eq(nameof(Promotion.Status), Status.Normal)
            );
            var sortBy = Sort.Descending(x => x.ID);
            var projection = Projection.Exclude(nameof(Promotion.ArticleList))
                .Exclude(nameof(Promotion.Article))
                .Exclude(nameof(Promotion.WeixinRelay));
            return await base.GetListAsync(filter: filter, projection: projection, sort: sortBy, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 根据活动ID集合查询状态正常的活动总数（收藏列表使用）
        /// </summary>
        /// <param name="idList">活动ID集合</param>
        /// <returns></returns>
        public async Task<long> GetFavoriteActivityCount(List<long> idList)
        {
            var filter = Filter.And(
                Filter.In(nameof(Promotion.ID), idList),
                Filter.Eq(nameof(Promotion.Status), Status.Normal)
            );
            return await base.CountAsync(filter);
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
        /// <param name="useWholeCalendarDays">是否按整天查询并返回标记日期需要的活动筛选标签和分类</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetActivityListByCondition(long mallId, PromotionUsedForType promotionUsedForType,
            long? categoryID, long? subCategoryID, bool? isNotShowInList, DateTime startTime, DateTime endTime,
            bool useWholeCalendarDays = false)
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
            if (useWholeCalendarDays)
            {
                startTime = startTime.Date;
                endTime = endTime.Date.AddTicks(TimeSpan.TicksPerDay - 1);
                filter &= Filter.Where(x => x.StartTime <= endTime && x.EndTime > startTime);
            }
            else
            {
                filter = Filter.And(filter,
                     Filter.Where(x => (x.StartTime < startTime && x.EndTime > startTime)  // 活动开始日期小于传入的开始日期且活动结束日期大于开始传入的开始日期
                                    || (x.StartTime >= startTime && x.EndTime <= endTime)  // 活动开始日期大于等于传入的开始日期且活动借宿日期小于等于传入的结束日期
                                    || (x.StartTime < endTime && x.EndTime > endTime)      // 活动开始日期小于传入的结束日期且活动结束日期大于传入的结束日期
                                    || (x.StartTime < startTime && x.EndTime > endTime))   // 活动开始日期小于传入的开始日期且活动结束日期大于传入的结束日期
                );
            }
            #endregion


            var projection = Projection.Include(nameof(Promotion.ID)).Include(x=>x.MallID).Include(x=>x.StartTime).Include(x=>x.EndTime).Include(x=>x.SessionType).Include(x => x.ShowEndTime).Include(x => x.ShowStartTime);
            if (useWholeCalendarDays)
            {
                projection = projection.Include(x => x.UserIdentityList).Include(x => x.CategoryID).Include(x => x.SubCategoryID);
            }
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
                                       .Include(x => x.IsHideSignCount)
                                       .Include(x => x.SubTitle)
                                       .Include(x => x.PayType)
                                       .Include(x => x.PayAmount)
                                       .Include(x => x.DeductionBonus)
                                       .Include(x => x.PhotoForList)
                                       .Include(x => x.MidPhotoForList)
                                       ;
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


        /// <summary>
        /// 根据会员卡等级获取优惠列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardTypeID"></param>
        /// <param name="categoryIdList"></param>
        /// <param name="subCategoryIdList"></param>
        /// <param name="orderField"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetUserCardTypePromotionList(long mallID,long cardTypeID,List<long>? categoryIdList,List<long>? subCategoryIdList, int orderField = 1, int pageIndex = 1,int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.NotShowInList,false)
                );
           
            /*filterList.Add(Filter.Or(
                     Filter.And(Filter.Where(x => x.EndTime > now && x.ShowStartTime == null)),
            Filter.Where(o => o.EndTime > now && o.ShowStartTime <= now && o.ShowEndTime >= now && o.ShowStartTime != null)
            ));*/
            var now = DateTime.Now;
            filter = Filter.And(
                            filter,
                            Filter.Or(
                                   Filter.Where(x => x.EndTime > now && x.ShowStartTime == null),
                                   Filter.Where(x => x.EndTime > now && x.ShowStartTime != null && x.ShowStartTime <= now && x.ShowEndTime >= now)
                                )
                );

            if (cardTypeID > 0)
            {
                filter = Filter.And(
                filter,
                Filter.Or(
                                       Filter.Eq(x => x.IsNeedCardType, false),
                                       Filter.Where(x => x.IsNeedCardType == true && x.IsAllCardType == true),
                                       Filter.Where(x => x.IsNeedCardType == true && x.IsAllCardType == false && x.MemberLimit != null && x.MemberLimit.MallCardTypeIDList!=null && x.MemberLimit.MallCardTypeIDList.Contains(cardTypeID))
                                        )
                    );
            }
            else
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.IsNeedCardType,false)
                    );
            }
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
            }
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

            var projection = Projection.Exclude(nameof(Promotion.ArticleList))
                .Exclude(nameof(Promotion.Article))
                .Exclude(nameof(Promotion.RewardPlanList))
                .Exclude(nameof(Promotion.MemberLimit))
                .Exclude(nameof(Promotion.Pact))
                .Exclude(nameof(Promotion.WeixinRelay));
            return await GetListAsync(filter: filter, projection: projection, sort: sortBy, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }

        #region 定制优惠
        /// <summary>
        /// 定制优惠
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="searchType">查询类型【0、全部；1、即将上线；2、进行中；3、往期优惠】</param>
        /// <param name="isSearchShowInList">是否只查询列表展示数据</param>
        /// <param name="orderField">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetJRCPromotionList(long mallID,long categoryID,int searchType,int showType, int orderField, List<long> categoryIdList, List<long> subCategoryIdList,DateTime? startDate,DateTime? endDate, int pageIndex = 1,int pageSize = 10)
        {
            var filter = GetPromotionFilter(mallID: mallID, categoryID: categoryID, searchType: searchType, showType: showType,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList,startDate:startDate,endDate:endDate);
            var sortBy = GetPromotionSort(orderField: orderField);
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sortBy, limit: pageSize, skip: skip);
        }

        #region 查询条件
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="searchType">查询类型</param>
        /// <param name="showType">是否查询列表展示</param>
        /// <returns></returns>
        private FilterDefinition<Promotion> GetPromotionFilter(long mallID, long categoryID, int searchType, int showType, List<long> categoryIdList, List<long> subCategoryIdList, DateTime? startDate, DateTime? endDate)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion),
                                Filter.Eq(x => x.Status, Status.Normal)
                );
           
            if (categoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID, categoryID)
                    );
            }
            if (showType == 1)
            {
                if (searchType == 3)
                {
                    filter = Filter.And(
                                   filter,
                                   Filter.Eq(x => x.NotShowInList, false)//,
                                   //Filter.Lt(x => x.ShowEndTime, DateTime.Now)
                       );
                }
                else
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Eq(x => x.NotShowInList, false),
                                    Filter.Where(x => (!x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue) || 
                                                      (x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowStartTime.Value<=DateTime.Now && x.ShowEndTime.Value >=DateTime.Now ))
                        );
                }
            }
            if (searchType > 0)
            {
                var cTime = DateTime.Now;
                if (startDate.HasValue && endDate.HasValue && startDate.Value > DateTime.MinValue && endDate.Value > DateTime.MinValue)
                {
                    switch (searchType)
                    {
                        case 1: //即将上线
                            filter = Filter.And(
                                            filter,
                                            //Filter.Gt(x => x.StartTime, cTime)
                                            Filter.Where(x => x.StartTime > cTime &&((x.StartTime <= startDate.Value && x.EndTime >= startDate.Value) || (x.StartTime > startDate.Value && x.StartTime <= endDate.Value)))
                                );
                            break;
                        case 2: //进行中
                            filter = Filter.And(
                                            filter,
                                            /*Filter.Lte(x => x.StartTime, cTime),
                                            Filter.Gt(x => x.EndTime, cTime)*/
                                            Filter.Where(x => x.StartTime <= cTime && x.EndTime > cTime && ((x.StartTime <= startDate.Value && x.EndTime >= startDate.Value) || (x.StartTime > startDate.Value && x.StartTime <= endDate.Value)))
                                );
                            break;
                        case 3:
                            filter = Filter.And(
                                            filter,
                                            //Filter.Lte(x => x.EndTime, cTime)
                                            Filter.Where(x => x.EndTime < cTime && ((x.StartTime <= startDate.Value && x.EndTime >= startDate.Value) || (x.StartTime > startDate.Value && x.StartTime <= endDate.Value)))
                                );
                            break;
                    }
                }
                else
                {
                    switch (searchType)
                    {
                        case 1: //即将上线
                            filter = Filter.And(
                                            filter,
                                            Filter.Gt(x => x.StartTime, cTime)
                                );
                            break;
                        case 2: //进行中
                            filter = Filter.And(
                                            filter,
                                            Filter.Lte(x => x.StartTime, cTime),
                                            Filter.Gt(x => x.EndTime, cTime)
                                );
                            break;
                        case 3:
                            filter = Filter.And(
                                            filter,
                                            Filter.Lte(x => x.EndTime, cTime)
                                );
                            break;
                    }
                }
            }
            else
            {
                if(startDate.HasValue && endDate.HasValue && startDate.Value > DateTime.MinValue && endDate.Value > DateTime.MinValue)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Where(x => (x.StartTime<=startDate.Value && x.EndTime >= startDate.Value) || ( x.StartTime > startDate.Value && x.StartTime <= endDate.Value) )
                        ) ;
                }
            }
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
            }

            return filter;
        }
        #endregion

        #region 获取排序
        /// <summary>
        /// 获取排序
        /// </summary>
        /// <param name="orderField"></param>
        /// <returns></returns>
        private SortDefinition<Promotion> GetPromotionSort(int orderField)
        {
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
            return sortBy;
        }
        #endregion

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
        public async Task<List<Promotion>> GetListByCondition(long mallId, DateTime startTime, DateTime endTime)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                                   Filter.Eq(x => x.UsedForType, PromotionUsedForType.Promotion),
                                   Filter.Eq(x => x.Status, Status.Normal),
                                   Filter.Eq(x => x.NotShowInList,false));

            #region 日期判断
            filter = Filter.And(filter,
                     Filter.Where(x => (x.StartTime < startTime && x.EndTime > startTime)  // 活动开始日期小于传入的开始日期且活动结束日期大于开始传入的开始日期
                                    || (x.StartTime >= startTime && x.StartTime <= endTime) // 活动开始时间在区间内
                   ),
                     // 展示时间判断
                     Filter.Where(x => (!x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue) || 
                                       (x.ShowStartTime.HasValue && x.ShowEndTime.HasValue &&  (
                                         (x.ShowStartTime.Value<startTime && x.ShowEndTime.Value>startTime) || 
                                         (x.ShowStartTime.Value >=startTime && x.ShowStartTime.Value <=endTime))
                                       )
                        )
                     );
            #endregion


            var projection = Projection.Include(nameof(Promotion.ID)).Include(x => x.MallID).Include(x => x.StartTime).Include(x => x.EndTime).Include(x => x.SessionType);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 查询活动数据
        /// <summary>
        /// 查询活动数据
        /// </summary>
        /// <param name="mallId">商场</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="categoryID">一级分类</param>
        /// <param name="subCategoryID">二级分类</param>
        /// <param name="keyQuery">关键字</param>
        /// <param name="orderField">排序【1、创建时间倒序；2、创建时间正序；3、权重排序；】</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetActList(long mallId, DateTime? startTime, DateTime? endTime, long? categoryID, long? subCategoryID, string keyQuery, int orderField=1,int pageIndex =1 ,int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                                   Filter.Eq(x => x.UsedForType, PromotionUsedForType.Activity),
                                   Filter.Eq(x => x.Status, Status.Normal),
                                   Filter.Eq(x => x.NotShowInList, false));
            if(categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryID,categoryID.Value)
                    );
            }
            if(subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.SubCategoryID, subCategoryID.Value)
                    );
            }
            if (!string.IsNullOrEmpty(keyQuery))
            {
                filter = Filter.And(
                               filter,
                               Filter.Where(x => x.Name.Contains(keyQuery))
                   );
            }
            #region 日期判断
            if (startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(filter,
                         Filter.Where(x => (x.StartTime <= startTime && x.EndTime >= startTime)  // 活动开始日期小于传入的开始日期且活动结束日期大于开始传入的开始日期
                                        || (x.StartTime >= startTime && x.StartTime <= endTime) // 活动开始时间在区间内
                       ),
                         // 展示时间判断
                         Filter.Where(x => (!x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue) ||
                                           (x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && (
                                             (x.ShowStartTime.Value < startTime && x.ShowEndTime.Value > startTime) ||
                                             (x.ShowStartTime.Value >= startTime && x.ShowStartTime.Value <= endTime))
                                           )
                            )
                         );
            }
            #endregion
            var sort = Sort.Descending(x => x.ID);
            if(orderField == 2)
            {
                sort = Sort.Ascending(x => x.ID);
            }
            else if (orderField == 3)
            {
                sort = Sort.Descending(x => x.Rank).Descending(x => x.ID);
            }
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);


        }


        #region 星天地活动列表查询

        /// <summary>
        /// 星天地活动列表查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="categoryID">一级分类ID</param>
        /// <param name="subCategoryID">二级分类ID</param>
        /// <param name="excludeCategoryIDList">排除一级分类ID集合</param>
        /// <param name="excludeSubCategoryIDList">排除二级分类ID集合</param>
        /// <param name="actSelLabel">筛选标签</param>
        /// <param name="actLabel">活动标签（特殊标签）</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="endTime">结束时间</param>
        /// <param name="usedForType">用途类型：1-活动，2-优惠</param>
        /// <param name="categoryIdList">一级分类ID集合</param>
        /// <param name="subCategoryIdList">二级分类ID集合</param>
        /// <param name="sort">排序方式：0-倒序，1-正序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <param name="dataType">数据类型：0-正常数据（默认），1-往期数据</param>
        /// <returns></returns>
        public async Task<List<Promotion>> GetXtdActList(long mallId, long? categoryID, long? subCategoryID, List<long> excludeCategoryIDList, List<long> excludeSubCategoryIDList, string actSelLabel, string actLabel, DateTime? startTime, DateTime? endTime, int usedForType = 1, List<long> categoryIdList = null, List<long> subCategoryIdList = null, int sort = 0, int pageIndex = 1, int pageSize = 10, int dataType = 0, long? cardTypeID = null)
        {
            // 用途类型：1-活动（默认），2-优惠；非 1/2 取值归一到活动
            var promotionUsedForType = usedForType == 2 ? PromotionUsedForType.Promotion : PromotionUsedForType.Activity;

            var filter = Filter.And(Filter.Eq(x => x.MallID, mallId),
                                   Filter.Eq(x => x.UsedForType, promotionUsedForType),
                                   Filter.Eq(x => x.Status, Status.Normal),
                                   //排除不在列表中展示的活动
                                   Filter.Eq(x => x.NotShowInList, false));

            // 未开启卡级领取限制的优惠仍应出现在任一卡级的结果中。
            if (usedForType == 2 && cardTypeID > 0)
            {
                filter = Filter.And(filter, Filter.Or(
                    Filter.Ne(x => x.MemberLimit.IsGetLimit, true),
                    Filter.Ne(x => x.MemberLimit.LimitType, 1),
                    Filter.Eq(x => x.IsAllCardType, true),
                    Filter.AnyEq(x => x.MemberLimit.MallCardTypeIDList, cardTypeID.Value)));
            }

            // 先排除一级分类集合
            if (excludeCategoryIDList != null && excludeCategoryIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !x.CategoryID.HasValue || !excludeCategoryIDList.Contains(x.CategoryID.Value)));
            }
            // 先排除二级分类集合
            if (excludeSubCategoryIDList != null && excludeSubCategoryIDList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !x.SubCategoryID.HasValue || !excludeSubCategoryIDList.Contains(x.SubCategoryID.Value)));
            }

            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.CategoryID, categoryID.Value));
            }
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.SubCategoryID, subCategoryID.Value));
            }
            // 一级分类ID集合（命中集合内任一分类）
            if (categoryIdList != null && categoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryID.HasValue && categoryIdList.Contains(x.CategoryID.Value)));
            }
            // 二级分类ID集合（命中集合内任一分类）
            if (subCategoryIdList != null && subCategoryIdList.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => x.SubCategoryID.HasValue && subCategoryIdList.Contains(x.SubCategoryID.Value)));
            }
            if (!string.IsNullOrEmpty(actSelLabel))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ActFilterList != null && x.ActFilterList.Any(f => f.Title == actSelLabel)));
            }
            if (!string.IsNullOrEmpty(actLabel))
            {
                filter = Filter.And(filter, Filter.Where(x => x.SpecialTagList != null && x.SpecialTagList.Any(t => t.Title == actLabel)));
            }

            #region 日期判断
            if (startTime.HasValue && endTime.HasValue)
            {
                filter = Filter.And(filter,
                         Filter.Where(x => (x.StartTime <= startTime && x.EndTime >= startTime)
                                        || (x.StartTime >= startTime && x.StartTime <= endTime)
                       ));
            }
            #endregion

            #region 数据类型判断（正常/往期）
            var now = DateTime.Now;
            if (dataType == 1)
            {
                // 往期数据：有展示时间则已过展示时间；无展示时间则已过活动时间
                filter = Filter.And(filter,
                         Filter.Or(
                             Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowEndTime.Value < now),
                             Filter.Where(x => !x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue && x.EndTime < now)
                         ));
            }
            else
            {
                // 正常数据：有展示时间则在展示期间内；无展示时间则活动时间未结束
                filter = Filter.And(filter,
                         Filter.Or(
                             Filter.Where(x => x.ShowStartTime.HasValue && x.ShowEndTime.HasValue && x.ShowStartTime.Value <= now && x.ShowEndTime.Value >= now),
                             Filter.Where(x => !x.ShowStartTime.HasValue && !x.ShowEndTime.HasValue && x.EndTime > now)
                         ));
            }
            #endregion

            /*// 排序：按修改时间（CreateTime）再按活动ID
            SortDefinition<Promotion> sortDef;
            if (sort == 1)
            {
                // 正序
                sortDef = Sort.Ascending(x => x.CreateTime).Ascending(x => x.ID);
            }
            else
            {
                // 倒序（默认）
                sortDef = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
            }*/
            var sortDef = Sort.Descending(x => x.ID);
            switch (sort)
            {
                case 1:
                    //默认选择权重排序（权重相同时按照活动开始时间升序排列）
                    sortDef = Sort.Descending(x => x.Rank).Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 2://开始时间升序
                    sortDef = Sort.Ascending(x => x.StartTime).Ascending(x => x.ID);
                    break;
                case 3://开始时间降序
                    sortDef = Sort.Descending(x => x.StartTime).Descending(x => x.ID);
                    break;
                case 4: //结束时间升序
                    sortDef = Sort.Ascending(x => x.EndTime).Ascending(x => x.ID);
                    break;
                case 5://结束时间降序
                    sortDef = Sort.Descending(x => x.EndTime).Descending(x => x.ID);
                    break;
                case 6://权重倒序
                    sortDef = Sort.Descending(x => x.Rank).Descending(x => x.ID);
                    break;
                case 7://发布时间倒序-->改为创建时间倒序
                    sortDef = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
                    break;
            }

            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sortDef, limit: pageSize, skip: skip);
        }

        #endregion

        #endregion

    }
}
