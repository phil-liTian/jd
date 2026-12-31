using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;
using System;
using System.Drawing.Printing;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanRepository))]
    public class TuanRepository : BaseRepository_Mongo<TuanOffer, long>, ITuanRepository
    {
        class TuanRepositorySync : BaseSyncRepository<TuanOffer, long>
        {
            public void IncreStock(long id, int stock)
            {
                if (id < 0 || stock <= 0)
                    return;
                var filter = Filter.Eq(t => t.ID, id);
                var update = Update.Inc(t => t.Stock, stock);
                base.UpdateOne(filter, update);
            }

            /// <summary>
            /// 同步新增已售数量
            /// </summary>
            /// <param name="id"></param>
            /// <param name="SaledNumber"></param>
            public void IncreSaledNumber(long id, int saledNumber)
            {
                if (id < 0 || saledNumber <= 0)
                    return;
                var filter = Filter.Eq(t => t.ID, id);
                var update = Update.Inc(t => t.Saled, saledNumber);
                base.UpdateOne(filter, update);
            }


            public TuanOffer GetTuanSync(long mallId, long tuanId)
            {
                if (mallId < 0 || tuanId <= 0)
                    return null;
                var filter = Filter.Eq(t => t.ID, tuanId)
                    & Filter.Eq(t => t.MallId, mallId);
                return base.Get(filter);
            }
        }

        TuanRepositorySync _syncRepository = null;
        TuanRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        public async Task<int> DecreStockAsync(long id, int stock)
        {
            if (id < 0 || stock <= 0)
                return 0;
            var filter = Filter.And(Filter.Eq(t => t.ID, id), Filter.Gte(t => t.Stock, stock));
            var update = Update.Inc(t => t.Stock, -stock);
            var entity = await base.FindOneAndUpdateAsync(filter, update);
            return entity != null ? 1 : 0;
        }

        public async Task<TuanOffer> GetTuanAsync(long id)
        {
            if (id < 0)
                return null;
            return await base.GetAsync(id);
        }

        public async Task IncreStockAsync(long id, int stock)
        {
            if (id < 0 || stock <= 0)
                return;
            var filter = Filter.Eq(t => t.ID, id);
            var update = Update.Inc(t => t.Stock, stock);
            await base.UpdateOneAsync(filter, update);
        }

        public void IncreStock(long id, int stock)
        {
            SyncRepository.IncreStock(id, stock);
        }
        /// <summary>
        /// 同步新增已售数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="stock"></param>
        public void IncreSaledNumberSync(long id, int saledNumber)
        {
            SyncRepository.IncreSaledNumber(id, saledNumber);
        }

        public async Task<List<TuanOffer>> GetTuanByCategoryID(long mallID, long categoryID, int pageIndex, int pageSize, TuanType? tuanType = null,int sortType = 0)
        {
            var now = DateTime.Now;
            var f = Filter.Where(x => x.MallId == mallID
            && x.ShowBeginTime <= now
            && x.ShowEndTime >= now
            && x.Status == Status.Normal
            && x.ShelfStatus == ShelfStatusType.ShelfOn && !x.IsNotShow);
            if (categoryID > 0)
            {
                f = Filter.And(f, Filter.Where(x => x.CategoryId == categoryID));
            }
            if (tuanType != null)
            {
                f = Filter.And(f, Filter.Where(x => x.Type == tuanType.Value));
            }
            var s = Sort.Combine(Sort.Descending(x => x.Weight), Sort.Descending(x => x.CreateTime));
            switch (sortType)
            {
                case 1:
                    s = Sort.Combine(Sort.Descending(x => x.Weight), Sort.Descending(x => x.ID));
                    break;
                case 2:
                    s = Sort.Combine(Sort.Ascending(x => x.Weight), Sort.Descending(x => x.ID));
                    break;
                default:
                    s = Sort.Combine(Sort.Descending(x => x.Weight), Sort.Descending(x => x.CreateTime));
                    break;
            }

            var list = await base.GetListAsync(filter: f, sort: s, limit: pageSize, skip: pageSize * pageIndex);
            return list;
        }

        public async Task IncreSaledAsync(long id, int saled)
        {
            if (id < 0 || saled <= 0)
                return;
            var filter = Filter.Eq(t => t.ID, id);
            var update = Update.Inc(t => t.Saled, saled);
            await base.UpdateOneAsync(filter, update);
        }

        public Task<List<TuanOffer>> GetByIds(IEnumerable<long> tids)
        {
            var filter = Filter.In(nameof(TuanOffer.ID), tids);
            var projection = Projection.Include(nameof(TuanOffer.ID)).Include(nameof(TuanOffer.CategoryId));
            return GetListAsync(filter, projection);
        }

        /// <summary>
        /// 团购查询，支持排序
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <param name="tuanName"></param>
        /// <param name="paging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="tuanType"></param>
        /// <param name="ShowLimit"></param>
        /// <param name="tuanSort"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<TuanOffer>>> GetTuan(List<long> mallIDList, long? categoryID, string tuanName, bool paging, int? pageIndex, int? pageSize, string tuanType = null, bool? ShowLimit = null, TuanSort tuanSort = TuanSort.Hot,bool? showHide=null)
        {
            var filter1 = Filter.Empty;
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filter1 = Filter.In(x => x.MallId, mallIDList);
            }
            var filter4 = Filter.And(Filter.Where(x => x.Status == Status.Normal), Filter.Where(x => x.ShelfStatus == ShelfStatusType.ShelfOn));
            var filter2 = Filter.Empty;
            var filter5 = Filter.Empty;//对展示时间进行过滤

            var filter6 = Filter.Empty;//对隐藏团购进行过滤
            if (categoryID.HasValue)
            {
                if (categoryID.Value != 0)
                {
                    filter2 = Filter.Eq(x => x.CategoryId, categoryID.Value);
                }
            }
            var filter3 = Filter.Empty;
            if (!string.IsNullOrWhiteSpace(tuanName))
            {
                filter3 = Filter.Where(x => x.Name.Contains(tuanName));
            }

            if (tuanType != null)
            {
                IEnumerable<TuanType> tuanTypesList = new List<TuanType>();
                try
                {
                    char[] tuanTypes = tuanType.ToArray();
                    tuanTypesList = tuanTypes.Select(l => (TuanType)(int.Parse(l.ToString())));
                }
                catch (Exception) { }
                filter3 = Filter.And(filter3, Filter.Where(x => tuanTypesList.Contains(x.Type)));
            }

            if (ShowLimit == true)
            {
                DateTime now = DateTime.Now;
                filter5 = Filter.Lte(nameof(TuanOffer.ShowBeginTime), now) & Filter.Gte(nameof(TuanOffer.ShowEndTime), now);
            }

            //过滤隐藏团购
            if (showHide.HasValue==false || showHide == null || showHide == false)
            {
                filter6 = Filter.Eq(nameof(TuanOffer.IsNotShow), false);
            }

            var filter = Filter.And(filter1, filter2, filter3, filter4, filter5, filter6);

            //整理不同的查询条件
            SortDefinition<TuanOffer> sort = null;

            switch (tuanSort)
            {
                case TuanSort.None:
                case TuanSort.Hot:
                    sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
                    break;
                case TuanSort.Newest:
                    sort = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
                    break;
                case TuanSort.oldest:
                    sort = Sort.Ascending(x => x.CreateTime).Descending(x => x.ID);
                    break;
                case TuanSort.PriceDown:
                    sort = Sort.Descending(x => x.Price).Descending(x => x.ID);
                    break;
                case TuanSort.PriceUp:
                    sort = Sort.Ascending(x => x.Price).Descending(x => x.ID);
                    break;
                default:
                    sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
                    break;
            }

            var cout = await base.GetCollection().CountAsync(filter: filter);
            var result = new List<TuanOffer>();

            if (paging)
                result = await base.GetListAsync(filter: filter, limit: pageSize.Value, skip: (pageIndex.Value - 1) * pageSize.Value, sort: sort);
            else
                result = await base.GetListAsync(filter: filter, sort: sort);
            var dic = new Tuple<long, List<TuanOffer>>(cout, result);
            return dic;
        }


        /// <summary>
        /// 通过团购ID查询团购信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="grouponIDs"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanListByTuanIDs(long mallID, List<long> grouponIDs)
        {
            //排除拼团类型
            List<TuanType> tuanTypeList = new List<TuanType>();
            tuanTypeList.Add(TuanType.Common);
            tuanTypeList.Add(TuanType.Flash);

            var filter = Filter.Eq(nameof(TuanOffer.MallId), mallID)
                & Filter.Eq(nameof(TuanOffer.Status), Status.Normal)
                & Filter.Eq(nameof(TuanOffer.ShelfStatus), ShelfStatusType.ShelfOn)
                & Filter.In(nameof(TuanOffer.ID), grouponIDs)
                & Filter.Eq(nameof(TuanOffer.IsNotShow), false)
                & Filter.Gte(nameof(TuanOffer.ShowEndTime), DateTime.Now)
                & Filter.In(nameof(TuanOffer.Type), tuanTypeList);
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.CreateTime);
            return await GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 通过分类ID查询团ID List
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="catrgoryId"></param>
        /// <returns></returns>
        public Task<List<TuanOffer>> GetTuanList(long mallId, List<long> catrgoryId)
        {
            var filter = Filter.Eq(nameof(TuanOffer.MallId), mallId)
                & Filter.In(nameof(TuanOffer.CategoryId), catrgoryId);
            var projection = Projection.Include(nameof(TuanOffer.ID));
            return this.GetListAsync(filter, projection);
        }


        public TuanOffer GetTuanSync(long mallId, long tuanId)
        {
            return SyncRepository.GetTuanSync(mallId, tuanId);
        }

        /// <summary>
        /// 根据TuanIDs获取团购列表
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> DoGetTuanListByTuanIDs(
            List<long> tuanIds
            , bool? showLimit
            , Status? status
            , ShelfStatusType? statusType
            , bool? isNotShow
            )
        {
            var filter = Filter.In(nameof(TuanOffer.ID), tuanIds);
            if (showLimit.HasValue && showLimit.Value)
            {
                DateTime now = DateTime.Now;
                filter = Filter.And(filter,
                          Filter.Lte(nameof(TuanOffer.ShowBeginTime), now)
                        , Filter.Gte(nameof(TuanOffer.ShowEndTime), now)
                    );
            }
            if (status.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.Status == status.Value));
            }
            if (statusType.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShelfStatus == statusType.Value));
            }
            if (isNotShow.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.IsNotShow == isNotShow.Value));
            }

            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 获取今日团购列表，缓存时间为1小时
        /// 按照目前的情况下看团购基本上是一天2000多个，目前缓存下来的压力不是很大
        /// </summary>
        /// <returns></returns>
        public Task<List<TuanOffer>> GetTodayTuanList()
        {
            var datetime = DateTime.Now;
            var filter = Filter.Eq(nameof(TuanOffer.Status), Status.Normal)
                & Filter.Lte(nameof(TuanOffer.ShowBeginTime), datetime.AddDays(1))
                & Filter.Gte(nameof(TuanOffer.ShowEndTime), datetime)
                & Filter.Lte(nameof(TuanOffer.BeginTime), datetime.AddDays(1))
                & Filter.Gte(nameof(TuanOffer.EndTime), datetime)
                & Filter.Eq(nameof(TuanOffer.ShelfStatus), ShelfStatusType.ShelfOn);
            var projection = Projection.Include(nameof(TuanOffer.ID)).Include(nameof(TuanOffer.Stock));
            return this.GetListAsync(filter, projection);
        }

        #region 促销优惠（协助AI增加）

        #region 根据条件查询团购数据
        /// <summary>
        /// 根据条件查询团购数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="shopIdList"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>,long>> GetMarketList(long mallID,string name, List<long> shopIdList = null, int sortType = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId,mallID),
                                Filter.Eq(x => x.IsNotShow,false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                                Filter.Eq(x => x.IsUseScope,true),
                                Filter.Eq(x => x.IsOpenScope,true),
                                Filter.Gt(x => x.EndTime,DateTime.Now),
                                Filter.Gt(x => x.ShowEndTime,DateTime.Now),
                                Filter.Lt(x => x.ShowBeginTime,DateTime.Now)

                );
            if(shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType,2),
                                Filter.AnyIn(x => x.ShopIDList,shopIdList)
                    );
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.Contains(name))
                    );
            }
            var count = await base.CountAsync(filter: filter);
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.UpdateTime).Descending(x => x.ID);
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.Type)
                                       .Include(x => x.MallId)
                                       .Include(x => x.MarketPrice)
                                       .Include(x => x.Price)
                                       .Include(x => x.BigImage)
                                       .Include(x => x.SmallImage)
                                       .Include(x => x.IsAllowScoreDeduct)
                                       .Include(x => x.MaxDeductAmount)
                                       .Include(x => x.MinDeductScore)
                                       .Include(x => x.BeginTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.GroupPrice)
                                       .Include(x => x.GroupPayAmount)
                                       .Include(x => x.GroupPayScore)

                                       ;
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: sort, projection: projection, limit: pageSize, skip: skip);
            return new Tuple<List<TuanOffer>, long>(list, count);
        }
        #endregion

        #region 判断是否存在促销活动
        /// <summary>
        /// 判断是否存在促销活动
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopIdList">商户集合</param>
        /// <returns></returns>
        public async Task<bool> GetIsHasMarket(long mallID, List<long> shopIdList = null)
        {
            var filter = Filter.And(
                              Filter.Eq(x => x.MallId, mallID),
                              Filter.Eq(x => x.IsNotShow, false),
                              Filter.Eq(x => x.Status, Status.Normal),
                              Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                              Filter.Eq(x => x.IsUseScope, true),
                              Filter.Eq(x => x.IsOpenScope, true),
                              Filter.Gt(x => x.EndTime, DateTime.Now),
                              Filter.Gt(x => x.ShowEndTime, DateTime.Now),
                              Filter.Lt(x => x.ShowBeginTime, DateTime.Now)

              );
            if (shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType, 2),
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                    );
            }
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #endregion

        #region 根据条件查询团购数据
        /// <summary>
        /// 根据条件查询团购数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIdList"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="isSearchWeight">查询权重【0、所有；1、权重大于0；2、权重等于0；】</param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetConsumeCardList(long mallID, List<long> shopIdList = null, int sortType = 0, int pageIndex = 1, int pageSize = 10, int isSearchWeight = 0)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId, mallID),
                                Filter.Eq(x => x.IsNotShow, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Gt(x => x.ShowEndTime, DateTime.Now),
                                Filter.Lt(x => x.ShowBeginTime, DateTime.Now)

                );
            if (shopIdList != null && shopIdList.Count > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ScopeType, 2),
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                    );
            }
            if (isSearchWeight > 0)
            {
                switch (isSearchWeight)
                {
                    case 1:
                        filter = Filter.And(
                                        filter,
                                        Filter.Gt(x => x.Weight, 0)
                            );
                        break;
                    case 2:
                        filter = Filter.And(
                                        filter,
                                        Filter.Eq(x => x.Weight, 0)
                            );
                        break;
                }
            }
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.UpdateTime).Descending(x => x.ID);
            /*var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.Type)
                                       .Include(x => x.MallId)
                                       .Include(x => x.MarketPrice)
                                       .Include(x => x.Price)
                                       .Include(x => x.BigImage)
                                       .Include(x => x.SmallImage)
                                       .Include(x => x.IsAllowScoreDeduct)
                                       .Include(x => x.MaxDeductAmount)
                                       .Include(x => x.MinDeductScore)
                                       .Include(x => x.BeginTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.GroupPrice)
                                       .Include(x => x.GroupPayAmount)
                                       .Include(x => x.GroupPayScore)
                                       .Include(x => x.ScopeType)
                                       .Include(x => x.ShopIDList)

                                       ;*/
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, /*projection: projection,*/ limit: pageSize, skip: skip);
        }
        #endregion

        #region 查询商场下包含了券规则的团购集合
        /// <summary>
        ///  查询商场下包含了券规则的团购集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ruleID">券规则ID</param>
        /// <returns></returns>
        public List<TuanOffer> GetListByCouponRuleID(long mallID,long ruleID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId,mallID),
                                Filter.Eq(x => x.IsUseScope,true),
                                Filter.Eq(x => x.IsOpenScope,true),
                                Filter.Where(x => x.CouponRuleIdList != null && x.CouponRuleIdList.Contains(ruleID)),
                                Filter.Or(
                                       Filter.Eq(x => x.Status, Status.Freezed),
                                       Filter.Eq(x => x.Status, Status.Normal)
                                    )
                );
            return base.GetList(filter: filter);
        }

        #endregion

        #region 同步修改团购数据
        /// <summary>
        /// 同步修改团购券适用方数据数据
        /// </summary>
        /// <param name="tuanOffer"></param>
        public void ModifyTuanCoupon(TuanOffer tuanOffer)
        {
            var filter = Filter.Eq(x => x.ID, tuanOffer.ID);
            var update = Update.Set(x => x.CouponRuleIdList, tuanOffer.CouponRuleIdList)
                               .Set(x => x.ScopeType, tuanOffer.ScopeType)
                               .Set(x => x.TuanCoupons, tuanOffer.TuanCoupons)
                               .Set(x => x.ShopIDList, tuanOffer.ShopIDList);
            base.UpdateOne(filter: filter, update: update);
        }
        #endregion

        #region 定制 -- 根据条件查询
        /// <summary>
        /// 定制 -- 根据条件查询
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="categoryID">分类ID</param>
        /// <param name="searchType">查询类型【0、全部；1、即将开始；2、进行中；3、已结束】</param>
        /// <param name="name">团购名称</param>
        /// <param name="tuanType">团购类型</param>
        /// <param name="showType">0、所有；1、展示时间；</param>
        /// <param name="tuanSort">排序默认最热</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanOfferList(long mallID, int categoryID, int searchType, string name, TuanType? tuanType, 
            int showType, TuanSort tuanSort, int pageIndex = 1,int pageSize = 10)
        {
            var filter = GetTuanFilter(mallID: mallID, categoryID: categoryID, searchType: searchType, name: name, tuanType: tuanType, showType: showType);
            //整理不同的查询条件
            var sort = GetTuanOffSort(tuanSort: tuanSort);
            var skip = (pageIndex - 1) * pageSize;
            return await base.GetListAsync(filter: filter, sort: sort, limit: pageSize, skip: skip);
        }
        #region 获取拼接查询条件
        private FilterDefinition<TuanOffer> GetTuanFilter(long mallID, int categoryID, int searchType, string name, TuanType? tuanType,int showType)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallId, mallID),
                               Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                               Filter.Eq(x => x.Status, Status.Normal)
               );
            if (categoryID > 0)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryId, categoryID)
                    );
            }
            if (searchType > 0)
            {
                switch (searchType)
                {
                    case 1:// 未开始  开始时间大于当前时间
                        filter = Filter.And(
                                        filter,
                                        Filter.Gt(x => x.BeginTime, DateTime.Now)
                            );
                        break;
                    case 2: //进行中
                        filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.BeginTime, DateTime.Now),
                                        Filter.Gt(x => x.EndTime, DateTime.Now)
                            );
                        break;
                    case 3: // 已结束，结束时间小于当前时间
                        filter = Filter.And(
                                        filter,
                                        Filter.Lte(x => x.EndTime, DateTime.Now)
                            );
                        break;
                }
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.Contains(name))
                    );
            }
            if (tuanType.HasValue)
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.Type, tuanType.Value)
                    );
            }
            if (showType == 1)
            {
                if (searchType != 3)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Eq(x => x.IsNotShow, false),
                                    Filter.Lte(x => x.ShowBeginTime, DateTime.Now),
                                    Filter.Gt(x => x.ShowEndTime, DateTime.Now)
                        );
                }
                else
                {
                    filter = Filter.And(
                                   filter,
                                   Filter.Eq(x => x.IsNotShow, false)//,
                                   //Filter.Lte(x => x.ShowBeginTime, DateTime.Now),
                                   //Filter.Lt(x => x.ShowEndTime, DateTime.Now)
                       );
                }
            }
            return filter;
        }
        #endregion

        #region 获取排序条件
        private SortDefinition<TuanOffer> GetTuanOffSort(TuanSort tuanSort)
        {
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
            switch (tuanSort)
            {
                case TuanSort.None:
                case TuanSort.Hot:
                    sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
                    break;
                case TuanSort.Newest:
                    sort = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);
                    break;
                case TuanSort.oldest:
                    sort = Sort.Ascending(x => x.CreateTime).Descending(x => x.ID);
                    break;
                case TuanSort.PriceDown:
                    sort = Sort.Descending(x => x.Price).Descending(x => x.ID);
                    break;
                case TuanSort.PriceUp:
                    sort = Sort.Ascending(x => x.Price).Descending(x => x.ID);
                    break;
                default:
                    sort = Sort.Descending(x => x.Weight).Descending(x => x.ID);
                    break;
            }
            return sort;
        }
        #endregion

        #endregion

        #region 根据条件查询 -- 导出团购列表
        public async Task<List<TuanOffer>> GetTuanListByModel(TuanListQueryModel model, int pageIndex, int limit)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId, model.MallID),
                                Filter.Ne(x => x.Status, Status.Deleted)
                );
            if (!string.IsNullOrEmpty(model.BeginTime))
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.BeginTime, DateTime.Parse(model.BeginTime + " 00:00:00"))
                    );
            }
            if (!string.IsNullOrEmpty(model.EndTime))
            {
                filter = Filter.And(
                                filter,
                                Filter.Lte(x => x.BeginTime, DateTime.Parse(model.EndTime + " 23:59:59"))
                    );
            }
            if (!string.IsNullOrEmpty(model.ShowBeginTime))
            {
                filter = Filter.And(
                                filter,
                                Filter.Gte(x => x.ShowBeginTime, DateTime.Parse(model.ShowBeginTime + " 00:00:00"))
                    );
            }
            if (!string.IsNullOrEmpty(model.ShowEndTime))
            {
                filter = Filter.And(
                                filter,
                                Filter.Lte(x => x.ShowEndTime, DateTime.Parse(model.ShowEndTime + " 23:59:59"))
                    );
            }
            if (!string.IsNullOrEmpty(model.Keyword))
            {
                filter = Filter.And(
                                filter,
                                Filter.Where(x => x.Name.Contains(model.Keyword))
                    );
            }
            if (!string.IsNullOrEmpty(model.Id))
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.ID,long.Parse(model.Id))
                    );
            }
            if (!string.IsNullOrEmpty(model.Category))
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.CategoryId, long.Parse(model.Category))
                    );
            }
            if (!string.IsNullOrEmpty(model.Type))
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.Type, (Enum.TuanType)int.Parse(model.Type))
                    );
            }
            if (!string.IsNullOrEmpty(model.EnableShareProfit))
            {
                bool isEnableShareProfit = bool.Parse(model.EnableShareProfit);
                if (isEnableShareProfit)
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Eq(x => x.EnableShareProfit, isEnableShareProfit)
                        );
                }
                else
                {
                    filter = Filter.And(
                                    filter,
                                    Filter.Where(x => !x.EnableShareProfit.HasValue || x.EnableShareProfit == isEnableShareProfit)
                        );
                }
            }
            return await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), limit, (pageIndex-1) * limit);
        }
        #endregion 查询商场商户下的有效团购
        /// <summary>
        /// 查询商场商户下的有效团购
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIdList"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanListByShop(long mallId,List<long> shopIdList)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId,mallId),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                                Filter.Eq(x => x.IsNotShow,false),
                                Filter.Lte(x => x.BeginTime,DateTime.Now),
                                Filter.Gt(x => x.EndTime,DateTime.Now),
                                Filter.Lte(x => x.ShowBeginTime,DateTime.Now),
                                Filter.Gt(x => x.ShowEndTime,DateTime.Now),
                                Filter.Eq(x => x.IsOpenScope,true),
                                Filter.Eq(x => x.IsUseScope,true),
                                Filter.Eq(x => x.ScopeType, 2),
                                //Filter.AnyIn(y => y.ShopIDList.Any(id=> shopIdList.Contains(id)))
                                Filter.AnyIn(x => x.ShopIDList, shopIdList)
                );
            return await base.GetListAsync(filter: filter);
        }

        #region 根据条件查询团购数据
        /// <summary>
        /// 根据条件查询团购数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>, long>> GetRecommendList(long mallID, string name,int type, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId, mallID),
                                Filter.Eq(x => x.IsNotShow, false),
                                Filter.Eq(x => x.Status, Status.Normal),
                                Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                                Filter.Eq(x => x.IsUseScope, true),
                                Filter.Eq(x => x.IsOpenScope, true),
                                Filter.Gt(x => x.EndTime, DateTime.Now),
                                Filter.Gt(x => x.ShowEndTime, DateTime.Now),
                                Filter.Lt(x => x.ShowBeginTime, DateTime.Now)

                );
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter,Filter.Where(x => x.Name.Contains(name)));
            }
            var searchType = TuanType.Common;
            switch (type)
            {
                case 3:
                    searchType = TuanType.Common;
                    break;
                case 4:
                    searchType = TuanType.Group;
                    break;
                case 5:
                    searchType = TuanType.Flash;
                    break;
                default:
                    searchType = TuanType.Common;
                    break;
            }
            filter = Filter.And(filter, Filter.Eq(x => x.Type, searchType));

            var totalCount = await base.CountAsync(filter);
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.UpdateTime).Descending(x => x.ID);
            var skip = (pageIndex - 1) * pageSize;
            var list = await base.GetListAsync(filter: filter, sort: sort,limit: pageSize, skip: skip);
            return new Tuple<List<TuanOffer>, long>(list, totalCount);
        }
        #endregion

        public async Task<List<TuanOffer>> GetListIdList(long mallID, int type, List<long> idList, int status)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.MallId, mallID),
                               Filter.Eq(x => x.IsUseScope, true),
                               Filter.Eq(x => x.IsOpenScope, true),
                               Filter.In(x => x.ID,idList)

              );
            if(status == 1)
            {
                filter = Filter.And(
                                filter,
                               Filter.Eq(x => x.IsNotShow, false),
                               Filter.Eq(x => x.Status, Status.Normal),
                               Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn),
                               Filter.Gt(x => x.EndTime, DateTime.Now),
                               Filter.Gt(x => x.ShowEndTime, DateTime.Now),
                               Filter.Lt(x => x.ShowBeginTime, DateTime.Now)

                    );
            }
            //排序 默认按权重排序，其次按上线时间倒序；
            var sort = Sort.Descending(x => x.Weight).Descending(x => x.UpdateTime).Descending(x => x.ID);
            return await base.GetListAsync(filter: filter, sort: sort);
        }
    }
}
