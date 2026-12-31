using MallCoo.Framework.MongoDB;
using Mc.Mall.Enum;
using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.MP.Repository
{
    /// <summary>
    /// 团购
    /// </summary>
    [DependencyIoc(typeof(TuanRepository))]
    public class TuanRepository : BaseRepository_Mongo<TuanOffer, long>
    {
        /// <summary>
        /// 查询条件
        /// </summary>
        private FilterDefinition<TuanOffer> filter;
        /// <summary>
        /// 查询团购分类
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>, long>> GetList(long mallID, string beginTime, string endTime, string showBeginTime, string showEndTime, string keyword, string id, string category, string type, string enableShareProfit, int pageIndex, int pageSize)
        {
            long count = await GetFilter(mallID, beginTime, endTime, showBeginTime, showEndTime, keyword, id, category, type, enableShareProfit);

            var list = await base.GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            return new Tuple<List<TuanOffer>, long>(list, count);
        }

        /// <summary>
        /// 查询团购列表Id
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanListByIds(long mallId, List<long> tuanIds)
        {
            var filter = Filter.Eq(nameof(TuanOffer.MallId), mallId)
                & Filter.In(nameof(TuanOffer.ID), tuanIds)
                & Filter.Ne(nameof(TuanOffer.Status), Status.Deleted);
            var project = Projection.Include(nameof(TuanOffer.ID))
                .Include(nameof(TuanOffer.CategoryId))
                .Include(nameof(TuanOffer.EndTime))
                .Include(nameof(TuanOffer.Name))
                .Include(nameof(TuanOffer.Price))
                .Include(nameof(TuanOffer.ShelfStatus))
                .Include(nameof(TuanOffer.Stock))
                .Include(nameof(TuanOffer.Type))
                .Include(nameof(TuanOffer.UpdateTime))
                .Include(nameof(TuanOffer.EndTime))
                .Include(nameof(TuanOffer.Status))
                .Include(nameof(TuanOffer.Updator));
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 查询团购 (统计团购分类下的团购数)
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetList(long mallID, long categoryId)
        {
            //long count = await GetFilter(MallId:MallId, category: categoryId);
            var list = await base.GetListAsync(x => x.MallId == mallID && x.CategoryId == categoryId && x.EndTime >= DateTime.Now, null, x => x.ID, SortType.Descending);

            return list;
        }

        /// <summary>
        /// 根据mallId获取团购列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetListByMallId(long mallID)
        {
            //long count = await GetFilter(MallId:MallId, category: categoryId);
            var list = await base.GetListAsync(x => x.MallId == mallID, null, x => x.ID, SortType.Descending);

            return list;
        }


        /// <summary>
        /// 查询团购 (所属分类，已上架)
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetList(long categoryId, ShelfStatusType type = ShelfStatusType.ShelfOn)
        {
            var list = await base.GetListAsync(x => x.CategoryId == categoryId && x.ShelfStatus == type, null, x => x.ID, SortType.Descending);

            return list;
        }

        /// <summary>
        /// 查询条件整合
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<long> GetFilter(long mallID, string beginTime = "", string endTime = "", string showBeginTime = "", string showEndTime = "", string keyword = "", string id = "", string category = "", string type = "", string enableShareProfit = "")
        {
            List<FilterDefinition<TuanOffer>> filterList = new List<FilterDefinition<TuanOffer>>();
            filterList.Add(Filter.Where(x => x.MallId == mallID && x.Status != Mall.Enum.Status.Deleted));
            if (!string.IsNullOrEmpty(beginTime))
            {
                //filterList.Add(Filter.Gte(x => x.BeginTime, DateTime.Parse(beginTime + " 00:00:00")));
                filterList.Add(Filter.Where(x => x.BeginTime >= DateTime.Parse(beginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(endTime))
            {
                //filterList.Add(Filter.Lte(x => x.EndTime, DateTime.Parse(endTime + " 23:59:59")));
                filterList.Add(Filter.Where(x => x.EndTime <= DateTime.Parse(endTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(showBeginTime))
            {
                filterList.Add(Filter.Where(x => x.ShowBeginTime >= DateTime.Parse(showBeginTime + " 00:00:00")));
            }
            if (!string.IsNullOrEmpty(showEndTime))
            {
                filterList.Add(Filter.Where(x => x.ShowEndTime <= DateTime.Parse(showEndTime + " 23:59:59")));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(keyword)));
            }
            if (!string.IsNullOrEmpty(id))
            {
                filterList.Add(Filter.Where(x => x.ID == long.Parse(id)));
            }
            if (!string.IsNullOrEmpty(category))
            {
                filterList.Add(Filter.Where(x => x.CategoryId == long.Parse(category)));
            }
            if (!string.IsNullOrEmpty(type))
            {
                filterList.Add(Filter.Where(x => x.Type == (Enum.TuanType)int.Parse(type)));
            }
            //是否支持分账
            if (!string.IsNullOrEmpty(enableShareProfit))
            {
                bool isEnableShareProfit = bool.Parse(enableShareProfit);
                if (isEnableShareProfit)
                {
                    filterList.Add(Filter.Where(x => x.EnableShareProfit == isEnableShareProfit));
                }
                else
                {
                    filterList.Add(Filter.Where(x => !x.EnableShareProfit.HasValue || x.EnableShareProfit == isEnableShareProfit));
                }
            }
            filter = Filter.And(filterList);
            return await base.CountAsync(filter: filter);
        }

        /// <summary>
        /// 修改团购状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        [BzLogImpl]
        public async Task<bool> ChangeStatus(long id, Mall.Enum.Status status)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.Status), status);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        [BzLogImpl]
        public async Task<bool> ChangeStatus(long id, Mall.Enum.Status status, long uid, string userName)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.Status), status).Set(nameof(TuanOffer.UpdateID), uid).Set(nameof(TuanOffer.Updator), userName).Set(nameof(TuanOffer.UpdateTime), DateTime.Now);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购上下架状态
        /// </summary>
        /// <param name="id">团购id</param>
        /// <param name="status">状态</param>
        /// <param name="uid">更新人id</param>
        /// <param name="userName">更新人name</param>
        /// <returns></returns>
        [BzLogImpl]
        public async Task<bool> ChangeShelfStatus(long id, Enum.ShelfStatusType status, long uid, string userName)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.ShelfStatus), status).Set(nameof(TuanOffer.UpdateID), uid).Set(nameof(TuanOffer.Updator), userName).Set(nameof(TuanOffer.UpdateTime), DateTime.Now);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购上下架状态 (通过团购分类id)
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeShelfStatusByCId(long categoryId, Enum.ShelfStatusType status)
        {
            var filter = Filter.Eq(nameof(TuanOffer.CategoryId), categoryId);
            var update = Update.Set(nameof(TuanOffer.ShelfStatus), status);

            return (await base.UpdateManyAsync(filter: filter, update: update)) != null;
        }


        /// <summary>
        /// 修改团购图片id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        [BzLogImpl]
        public async Task<bool> UpdateTuanPhotoID(TuanOffer tuan)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), tuan.ID);
            var update = Update.Set(nameof(TuanOffer.BigPhotoID), tuan.BigPhotoID).Set(nameof(TuanOffer.SmallPhotoID), tuan.SmallPhotoID);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购库存
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        [BzLogImpl]
        public async Task<bool> UpdateTuanStock(long id, int stock)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            //var update = Update.Set(nameof(TuanOffer.Stock), stock);
            var update = Update.Inc(nameof(TuanOffer.Stock), stock);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 修改团购版本号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanCount"></param>
        /// <returns></returns>
        public async Task<bool> UpdateTuanVersion(long id)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Inc(nameof(TuanOffer.Version), 1);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        public Task<List<TuanOffer>> GetByIds(IEnumerable<long> tids)
        {
            if (tids != null && tids.Count() > 0)
            {
                var filter = Filter.In(nameof(TuanOffer.ID), tids);
                var projection = Projection.Include(nameof(TuanOffer.ID)).Include(nameof(TuanOffer.CategoryId))
                    .Include(nameof(TuanOffer.IsOpenMemberLevelDiscount));
                return GetListAsync(filter, projection);
            }
            return null;
        }

        /// <summary>
        /// 修改团购排序权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="weight"></param>
        /// <returns></returns>
        [BzLogImpl]
        public async Task<bool> UpdateTuanWeight(long id, int weight)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.Weight), weight);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        /// <summary>
        /// 根据团购Ids获取团购列表
        /// </summary>
        /// <param name="tids"></param>
        /// <returns></returns>
        public Task<List<TuanOffer>> GetTuanListByIds(IEnumerable<long> tids)
        {
            var filter = Filter.In(nameof(TuanOffer.ID), tids);
            var sort = Sort.Descending(nameof(TuanOffer.ID));
            return GetListAsync(filter, null, sort);
        }



        /// <summary>
        /// 获取可供选择的营销活动商品
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="keyword"></param>
        /// <param name="tids"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>, long>> GetTuanListByNameAndTids(long mallId, string keyword, IEnumerable<long> tids, int pageIndex, int pageSize)
        {

            var filter = Filter.Where(x => x.MallId == mallId);
            filter = Filter.And(filter, Filter.Where(x => x.Status != Status.Deleted));
            if (tids.Count() > 0)
            {
                filter = Filter.And(filter, Filter.Where(x => !tids.Contains(x.ID)));
            }
            //团购名称
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(keyword)));
            }
            var sort = Sort.Descending(nameof(TuanOffer.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<TuanOffer>, long>(list, count);
        }


        /// <summary>
        /// 根据名称获取团购列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="name"></param>
        /// <param name="isfilter"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>, long>> GetTuanListByName(long mallId, string name, bool isfilter, int pageIndex, int pageSize)
        {
            DateTime now = DateTime.Now;
            var filter = Filter.Where(x => x.MallId == mallId && x.Status != Status.Deleted);
            if (isfilter)
            {
                //对展示时间进行过滤
                filter = Filter.And(filter, Filter.Lte(nameof(TuanOffer.ShowBeginTime), now) & Filter.Gte(nameof(TuanOffer.ShowEndTime), now));
                //对上下架状态
                filter = Filter.And(filter, Filter.Where(x => x.ShelfStatus == ShelfStatusType.ShelfOn));
            }
            //团购名称
            if (!string.IsNullOrWhiteSpace(name))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(name)));
            }
            var sort = Sort.Descending(nameof(TuanOffer.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<TuanOffer>, long>(list, count);
        }


        /// <summary>
        /// 获取团购组件团购列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="keyword"></param>
        /// <param name="tids"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<TuanOffer>, long>> GetPopTuanList(long mallId, string tuanName, string categoryId, string type, int pageIndex, int pageSize)
        {
            DateTime now = DateTime.Now;

            var filter = Filter.Where(x => x.MallId == mallId);
            filter = Filter.And(filter, Filter.Where(x => x.Status == Status.Normal && x.ShelfStatus == ShelfStatusType.ShelfOn));

            ////对展示时间进行过滤
            //filter = Filter.And(filter, Filter.Lte(nameof(TuanOffer.ShowBeginTime), now) & Filter.Gte(nameof(TuanOffer.ShowEndTime), now));

            //团购名称
            if (!string.IsNullOrWhiteSpace(tuanName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Name.Contains(tuanName)));
            }
            if (!string.IsNullOrEmpty(categoryId))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CategoryId == long.Parse(categoryId)));
            }
            if (!string.IsNullOrEmpty(type))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Type == (Enum.TuanType)int.Parse(type)));
            }
            var sort = Sort.Descending(nameof(TuanOffer.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<TuanOffer>, long>(list, count);
        }



        /// <summary>
        /// 更新限购参数
        /// </summary>
        /// <param name="id"></param>
        /// <param name="buyLimitParam"></param>
        /// <returns></returns>
        public async Task<bool> SetLimitParams(long id, BuyLimitParam buyLimitParam)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.BuyLimitParams), buyLimitParam);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }


        public async Task<bool> UpdateTuanShareData(long id)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.AllowShare), true);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }


        /// <summary>
        /// 根据mallId获取没有删除的团购
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanListByMallIdNeedMallCardNotDeleted(long mallId)
        {
            var filter = Filter.Eq(nameof(TuanOffer.MallId), mallId)
                 & Filter.Eq(nameof(TuanOffer.NeedMallCard), true)
                & Filter.Ne(nameof(TuanOffer.Status), Status.Deleted);
            var project = Projection.Include(nameof(TuanOffer.ID))
                .Include(nameof(TuanOffer.Name))
                .Include(nameof(TuanOffer.Type))
                .Include(nameof(TuanOffer.UpdateTime))
                .Include(nameof(TuanOffer.NeedMallCard))
                .Include(nameof(TuanOffer.MallCardTypes))
                .Include(nameof(TuanOffer.Status));
            return await GetListAsync(filter);
        }


        /// <summary>
        /// 设置会员卡类型
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallCardTypes"></param>
        /// <returns></returns>
        public async Task<bool> SetMallCardTypes(long id, List<MallCardTypeObj> mallCardTypes)
        {
            var filter = Filter.Eq(nameof(TuanOffer.ID), id);
            var update = Update.Set(nameof(TuanOffer.MallCardTypes), mallCardTypes);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 根据id集合查询
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetByIdList(List<long> idList)
        {
            var filter = Filter.In(x => x.ID,idList);
            var projection = Projection.Include(x => x.MallId);
            return await GetListAsync(filter);
        }
    }
}
