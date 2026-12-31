using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMEntity = Mc.Mall.Entity;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 活动优惠仓储
    /// </summary>
    public class PromotionRepo : MallSPBaseRepository_Mongo<MMEntity.Promotion, long>
    {
        /// <summary>
        /// 获取该商场活动优惠列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="state">1|进行中，2|即将开始，3|已结束</param>
        /// <param name="showState">1|是展示状态且在展示时间内</param>
        /// <returns></returns>
        public async Task<List<MMEntity.Promotion>> GetList(long mallID, PromotionUsedForType? usedForType, long? categoryID, long? subCategoryID, int sortField = 1,
            int pageIndex = 1, int pageSize = 10, int? state = null, int? showState = null, int? showInListType = null, int searchStatus = 0,string actName = "")
        {
            List<FilterDefinition<MMEntity.Promotion>> filterList = new List<FilterDefinition<MMEntity.Promotion>>();
            filterList.Add(Filter.And(Filter.Eq(nameof(MMEntity.Promotion.MallID), mallID)
                ));
            if(searchStatus == 0)
            {
                filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            }
            else
            {
                filterList.Add(Filter.Or(
                                   Filter.Eq(x => x.Status, Status.Normal),
                                   Filter.Eq(x => x.Status, Status.Freezed)
                                   ));
            }
            if (!string.IsNullOrEmpty(actName))
            {
                filterList.Add(
                           Filter.Where(x => x.Name.ToLower().Contains(actName.ToLower()))
                    );
            }
            if(!showInListType.HasValue || showInListType.Value!=1)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.NotShowInList), false));
            }

            if (usedForType.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.UsedForType), usedForType));
            }
            //一级分类
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.CategoryID), categoryID));
            }
            //二级分类
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.SubCategoryID), subCategoryID));
            }
            if (state.HasValue)
            {
                switch (state.Value)
                {
                    case 1:
                        filterList.Add(Filter.Gt(nameof(MMEntity.Promotion.StartTime), DateTime.Now));
                        break;
                    case 2:
                        filterList.Add(Filter.Lt(nameof(MMEntity.Promotion.StartTime), DateTime.Now));
                        filterList.Add(Filter.Gt(nameof(MMEntity.Promotion.EndTime), DateTime.Now));
                        break;
                    case 3:
                        filterList.Add(Filter.Lt(nameof(MMEntity.Promotion.EndTime), DateTime.Now));
                        break;
                }
            }

            if (showState.HasValue)
            {
                switch (showState.Value)
                {
                    case 1:
                        filterList.Add(
                            Filter.Or(
                                Filter.Or(
                                    Filter.Eq<DateTime?>(nameof(MMEntity.Promotion.ShowStartTime), null),
                                    Filter.Eq<DateTime?>(nameof(MMEntity.Promotion.ShowEndTime), null)
                                ),
                                Filter.And(
                                    Filter.Lt(nameof(MMEntity.Promotion.ShowStartTime), DateTime.Now),
                                    Filter.Gt(nameof(MMEntity.Promotion.ShowEndTime), DateTime.Now))
                                )
                            );
                        break;
                }
            }

            #region 设置排序
            var sortBy = Sort.Descending(x => x.ID);
            switch (sortField)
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
            var projection = Projection.Include(nameof(MMEntity.Promotion.ID))
                .Include(nameof(MMEntity.Promotion.Name))
                .Include(nameof(MMEntity.Promotion.SubTitle))
                .Include(nameof(MMEntity.Promotion.CategoryID))
                .Include(nameof(MMEntity.Promotion.SubCategoryID))
                .Include(nameof(MMEntity.Promotion.Photo))
                .Include(nameof(MMEntity.Promotion.PhotoForList))
                .Include(nameof(MMEntity.Promotion.Status))
                .Include(nameof(MMEntity.Promotion.StartTime))
                .Include(nameof(MMEntity.Promotion.EndTime))
                .Include(nameof(MMEntity.Promotion.Pact))
                .Include(nameof(MMEntity.Promotion.Article))
                .Include(nameof(MMEntity.Promotion.UsedForType))
                .Include(nameof(MMEntity.Promotion.Rank))
                .Include(nameof(MMEntity.Promotion.IsNeedSign))
                .Include(nameof(MMEntity.Promotion.IsAudit))
                .Include(nameof(MMEntity.Promotion.SignStartTime))
                .Include(nameof(MMEntity.Promotion.SignEndTime))
                .Include(nameof(MMEntity.Promotion.IsBindMobile))
                .Include(nameof(MMEntity.Promotion.IsNeedCardType))
                .Include(nameof(MMEntity.Promotion.IsAllCardType))
                .Include(nameof(MMEntity.Promotion.MallCardTypeIDList))
                .Include(nameof(MMEntity.Promotion.MallCardTypeName))
                .Include(nameof(MMEntity.Promotion.IsDeductionBonus))
                .Include(nameof(MMEntity.Promotion.DeductionBonus))
                .Include(nameof(MMEntity.Promotion.ShowStartTime))
                .Include(nameof(MMEntity.Promotion.ShowEndTime))
                .Include(nameof(MMEntity.Promotion.CreateTime))
                .Include(nameof(MMEntity.Promotion.TotalCountLimit));
            var list = await GetListAsync(filter, projection, sortBy, pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MMEntity.Promotion> Get(long id, long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(MMEntity.Promotion.ID), id), Filter.Eq(nameof(MMEntity.Promotion.MallID), mallID), Filter.Eq(nameof(MMEntity.Promotion.Status), Status.Normal));
            return await GetAsync(filter: filter);
        }

        /// <summary>
        /// 获取该商场活动优惠列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="state">1|进行中，2|即将开始，3|已结束</param>
        /// <param name="showState">1|是展示状态且在展示时间内</param>
        /// <returns></returns>
        public async Task<Tuple<List<MMEntity.Promotion>, long>> GetListWithTotal(long mallID, PromotionUsedForType? usedForType, long? categoryID, long? subCategoryID, int sortField = 1, int pageIndex = 1, int pageSize = 10, int? state = null, int? showState = null)
        {
            List<FilterDefinition<MMEntity.Promotion>> filterList = new List<FilterDefinition<MMEntity.Promotion>>();
            filterList.Add(Filter.And(Filter.Eq(nameof(MMEntity.Promotion.MallID), mallID)
                , Filter.Eq(nameof(MMEntity.Promotion.Status), Status.Normal)
                , Filter.Eq(nameof(MMEntity.Promotion.NotShowInList), false)));
            if (usedForType.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.UsedForType), usedForType));
            }
            //一级分类
            if (categoryID.HasValue && categoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.CategoryID), categoryID));
            }
            //二级分类
            if (subCategoryID.HasValue && subCategoryID.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(MMEntity.Promotion.SubCategoryID), subCategoryID));
            }
            if (state.HasValue)
            {
                switch (state.Value)
                {
                    case 1:
                        filterList.Add(Filter.Gt(nameof(MMEntity.Promotion.StartTime), DateTime.Now));
                        break;
                    case 2:
                        filterList.Add(Filter.Lt(nameof(MMEntity.Promotion.StartTime), DateTime.Now));
                        filterList.Add(Filter.Gt(nameof(MMEntity.Promotion.EndTime), DateTime.Now));
                        break;
                    case 3:
                        filterList.Add(Filter.Lt(nameof(MMEntity.Promotion.EndTime), DateTime.Now));
                        break;
                }
            }

            if (showState.HasValue)
            {
                switch (showState.Value)
                {
                    case 1:
                        filterList.Add(
                            Filter.Or(
                                Filter.Or(
                                    Filter.Eq<DateTime?>(nameof(MMEntity.Promotion.ShowStartTime), null),
                                    Filter.Eq<DateTime?>(nameof(MMEntity.Promotion.ShowEndTime), null)
                                ),
                                Filter.And(
                                    Filter.Lt(nameof(MMEntity.Promotion.ShowStartTime), DateTime.Now),
                                    Filter.Gt(nameof(MMEntity.Promotion.ShowEndTime), DateTime.Now))
                                )
                            );
                        break;
                }
            }

            #region 设置排序
            var sortBy = Sort.Descending(x => x.ID);
            switch (sortField)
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
            var projection = Projection.Include(nameof(MMEntity.Promotion.ID))
                .Include(nameof(MMEntity.Promotion.Name))
                .Include(nameof(MMEntity.Promotion.SubTitle))
                .Include(nameof(MMEntity.Promotion.CategoryID))
                .Include(nameof(MMEntity.Promotion.SubCategoryID))
                .Include(nameof(MMEntity.Promotion.Photo))
                .Include(nameof(MMEntity.Promotion.Status))
                .Include(nameof(MMEntity.Promotion.StartTime))
                .Include(nameof(MMEntity.Promotion.EndTime))
                .Include(nameof(MMEntity.Promotion.Pact))
                .Include(nameof(MMEntity.Promotion.Article))
                .Include(nameof(MMEntity.Promotion.UsedForType))
                .Include(nameof(MMEntity.Promotion.Rank))
                .Include(nameof(MMEntity.Promotion.IsNeedSign))
                .Include(nameof(MMEntity.Promotion.IsAudit))
                .Include(nameof(MMEntity.Promotion.SignStartTime))
                .Include(nameof(MMEntity.Promotion.SignEndTime))
                .Include(nameof(MMEntity.Promotion.IsBindMobile))
                .Include(nameof(MMEntity.Promotion.IsNeedCardType))
                .Include(nameof(MMEntity.Promotion.IsAllCardType))
                .Include(nameof(MMEntity.Promotion.MallCardTypeIDList))
                .Include(nameof(MMEntity.Promotion.MallCardTypeName))
                .Include(nameof(MMEntity.Promotion.IsDeductionBonus))
                .Include(nameof(MMEntity.Promotion.DeductionBonus))
                .Include(nameof(MMEntity.Promotion.CreateTime))
                .Include(nameof(MMEntity.Promotion.TotalCountLimit));
            var list = await GetListAsync(filter, projection, sortBy, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<MMEntity.Promotion>, long>(list, count);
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
        public async Task<Tuple<List<MMEntity.Promotion>, long>> GetListWithTotal(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, string keyword = "", string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(usedForType, mallID, status, startTime, endTime, name, ID, CategoryID, SubCategoryID, NotShowInList, Plane, keyword);

            SortDefinition<MMEntity.Promotion> sort = null;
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
                case "Rank":
                    sort = sd == "desc" ? Sort.Descending(t => t.Rank) : Sort.Ascending(t => t.Rank);
                    break;
                default:
                    sort = sd == "desc" ? PromotionRepo.Sort.Descending(t => t.ID) : PromotionRepo.Sort.Ascending(t => t.ID);
                    break;
            }
            long count = 0;
            try
            {

                count = await CountAsync(filter);
            }
            catch (Exception e)
            {
            }
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            var list = await GetListAsync(filter, sort: sort, limit: limit, skip: skip);
            return new Tuple<List<MMEntity.Promotion>, long>(list, count);
        }

        FilterDefinition<MMEntity.Promotion> GetListFilter(PromotionUsedForType usedForType, long mallID, Status? status, DateTime? startTime, DateTime? endTime, string name, long? ID, long? CategoryID, long? SubCategoryID, bool? NotShowInList, int? Plane, string keyword = "")
        {
            List<FilterDefinition<MMEntity.Promotion>> filterList = new List<FilterDefinition<MMEntity.Promotion>>();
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
            if (CategoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CategoryID, CategoryID.Value));
            }
            if (SubCategoryID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.SubCategoryID, SubCategoryID.Value));
            }
            if (NotShowInList.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.NotShowInList, NotShowInList.Value));
            }
            if (Plane.HasValue)
            {
                if (Plane.Value == 0)//即将开始
                {
                    filterList.Add(Filter.Gt(x => x.StartTime, DateTime.Now));
                }
                else if (Plane.Value == 2)//已结束
                {
                    filterList.Add(Filter.Lt(x => x.EndTime, DateTime.Now));
                }
                else if (Plane.Value == 1)//进行中
                {
                    filterList.Add(Filter.Lte(x => x.StartTime, DateTime.Now));
                    filterList.Add(Filter.Gt(x => x.EndTime, DateTime.Now));
                }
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

            var filter = Filter.And(filterList);
            return filter;
        }


        /// <summary>
        /// 根据ID集合获取对应的Promotion优惠集合
        /// 即将开始和进行中的优惠都在可取范围
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<MMEntity.Promotion>> GetPromotionList(long mallID, List<long> IDList, PromotionUsedForType promotionUsedForType)
        {
            List<FilterDefinition<MMEntity.Promotion>> filterList = new List<FilterDefinition<MMEntity.Promotion>>();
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
                .Include(x => x.Photo).Include(x => x.PhotoForList);

            return await GetListAsync(filter: filter, sort: sortBy, projection: projection);
        }
        #region 优惠查询
        /// <summary>
        /// 根据ID集合获取对应的Promotion优惠ID集合
        /// 即将开始和进行中的优惠都在可取范围
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<MMEntity.Promotion>> GetPIDList(ILookup<long, Mall.Entity.ShopPromotion> shopPLookup, PromotionUsedForType promotionUsedForType)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.UsedForType == promotionUsedForType && !x.NotShowInList && x.EndTime > DateTime.Now);

            var mallFilter = Filter.Empty;

            foreach (var shopP in shopPLookup)
            {
                IEnumerable<long> promotionIDs = shopP.ToList().Select(x => x.PromotionID).Distinct();
                var mallIDFilter = Filter.Where(x => x.MallID == shopP.Key && promotionIDs.Contains(x.ID));

                mallFilter = mallFilter == Filter.Empty ? mallIDFilter : Filter.Or(mallIDFilter, mallFilter);
            }

            filter = Filter.And(filter, mallFilter);

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            var result = await GetListAsync(filter: filter, projection: projection);
            return result;
            //return result.Select(x => x.ID).ToList();


            //List<FilterDefinition<MMEntity.Promotion>> filterList = new List<FilterDefinition<MMEntity.Promotion>>();
            //filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            //filterList.Add(Filter.Eq(x => x.UsedForType, promotionUsedForType));
            //filterList.Add(Filter.In(x => x.ID, IDList));
            ////过滤不在列表中展示的数据
            //filterList.Add(Filter.Eq(x => x.NotShowInList, false));
            ////过滤掉过期的优惠
            //filterList.Add(Filter.Gte(x => x.EndTime, DateTime.Now));
            //var filter = Filter.And(filterList);


            //List<long> pidList = null;
            //if (result == null)
            //{
            //    pidList = new List<long>();
            //}
            //else
            //{
            //    pidList = result.Select(x => x.ID).ToList();
            //}
            //return pidList;
        }

        #endregion

        #region 活动
        /// <summary>
        /// 根据ID集合获取对应的Promotion优惠ID集合
        /// 即将开始和进行中的优惠都在可取范围
        /// </summary>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<MMEntity.Promotion>> GetPIDListByShopActivity(ILookup<long, Mall.Entity.ShopActivity> shopALookup, PromotionUsedForType promotionUsedForType)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.UsedForType == promotionUsedForType && !x.NotShowInList && x.EndTime > DateTime.Now);

            var mallFilter = Filter.Empty;

            foreach (var shopP in shopALookup)
            {
                IEnumerable<long> promotionIDs = shopP.ToList().Select(x => x.ActivityID).Distinct();
                var mallIDFilter = Filter.Where(x => x.MallID == shopP.Key && promotionIDs.Contains(x.ID));

                mallFilter = mallFilter == Filter.Empty ? mallIDFilter : Filter.Or(mallIDFilter, mallFilter);
            }

            filter = Filter.And(filter, mallFilter);

            var projection = Projection.Include(x => x.ID).Include(x => x.MallID);

            var result = await GetListAsync(filter: filter, projection: projection);
            //return result.Select(x => x.ID).ToList();
            return result;

        }
        #endregion


        /// <summary>
        /// 根据优惠ID列表或商场列表查询所有优惠
        /// </summary>
        /// <param name="promotionIDList">优惠ID列表</param>
        /// <param name="mallIDList">活动ID列表</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetPromotionListByIDList(List<long> promotionIDList, List<long> mallIDList)
        {
            var filter = Filter.Where(x => x.UsedForType == Mall.Enum.PromotionUsedForType.Promotion);
            if (promotionIDList != null && promotionIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => promotionIDList.Contains(x.ID));
            }
            if (mallIDList != null && mallIDList.Count > 0)
            {
                filter = filter & Filter.Where(x => mallIDList.Contains(x.MallID));
            }
            return await base.GetListAsync(filter);
        }

        #region 通过Id查询返回需要的数据
        public async Task<Mall.Entity.Promotion> GetActiviy(long id)
        {
            var filter = Filter.Eq(x => x.ID,id);
            var projection = Projection.Include(x => x.Name)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.SignStartTime);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 定制 --仅返回ID、名称与状态
        /// <summary>
        /// 定制 --仅返回ID、名称与状态
        /// </summary>
        /// <param name="idList">id集合</param>
        /// <param name="usedForType">查询类型【1、活动；2、优惠】</param>
        /// <returns></returns>
        public async Task<List<Mall.Entity.Promotion>> GetPromotions(List<long> idList, PromotionUsedForType usedForType)
        {
            var filter = Filter.And(
                                Filter.In(x => x.ID,idList),
                                Filter.Eq(x => x.UsedForType,usedForType)
                );
            var projection = Projection.Include(x => x.ID)
                                       .Include(x => x.Status)
                                       .Include(x => x.Name)
                                       .Include(x => x.StartTime)
                                       .Include(x => x.EndTime)
                                       .Include(x => x.IsNeedSign)
                                       .Include(x => x.SignStartTime)
                                       .Include(x => x.SignEndTime)
                                       ;
            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 根据ID查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public Task<Mall.Entity.Promotion> GetPromotionByID(long id, long mallId)
        {
            var filter = Filter.Eq(x => x.ID, id) & Filter.Eq(x=> x.MallID, mallId);
            return base.GetAsync(filter: filter);
        }

        #endregion
    }
}
