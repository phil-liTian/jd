using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using MongoDB.Driver;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(ITuanActivityRepository))]
    public class TuanActivityRepository : BaseRepository_Mongo<TuanActivity, long>, ITuanActivityRepository
    {


        class TuanActivityRepositorySync : BaseSyncRepository<TuanActivity, long>
        {
            //public void IncreStock(long id, int stock)
            //{
            //    if (id < 0 || stock <= 0)
            //        return;
            //    var filter = Filter.Eq(t => t.ID, id);
            //    var update = Update.Inc(t => t.Stock, stock);
            //    base.UpdateOne(filter, update);
            //}


            public TuanActivity GetTuanActivitySync(long mallId, long Id)
            {
                if (mallId < 0 || Id <= 0)
                    return null;
                var filter = Filter.Eq(t => t.ID, Id)
                    & Filter.Eq(t => t.MallId, mallId)
                    & Filter.Eq(t => t.Status, TuanActivityStatus.Normal);
                return base.Get(filter);
            }
        }

        TuanActivityRepositorySync _syncRepository = null;
        TuanActivityRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new TuanActivityRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }



        /// <summary>
        /// 获取单个营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<TuanActivity> GetActivityById(long mallId, long Id)
        {
            var f = Filter.Where(x => x.MallId == mallId
                   && x.ID == Id
                   && x.Status == TuanActivityStatus.Normal);
            var reult = await base.GetAsync(filter: f);
            return reult;
        }
        /// <summary>
        /// 获取营销活动列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="IdList"></param>
        /// <returns></returns>
        public async Task<List<TuanActivity>> GetActivityByIds(long mallId, IEnumerable<long> IdList)
        {
            var f = Filter.Where(x => x.MallId == mallId
                    && x.Status == TuanActivityStatus.Normal
                    && IdList.Contains(x.ID));
            var reult = await base.GetListAsync(filter: f);
            return reult;
        }
        /// <summary>
        /// 获取商品限购机会活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="paging"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, List<TuanActivity>>> GetActivity(long mallID, string name, bool paging, int? pageIndex, int? pageSize)
        {
            var filter1 = Filter.Where(x => x.MallId == mallID
                    && x.Status == TuanActivityStatus.Normal && x.GoodsLimitType == GoodsLimitType.BuyChance);
            var filterName = Filter.Empty;
            if (!string.IsNullOrEmpty(name))
            {
                filterName = Filter.Where(x => x.Name.Contains(name));
            }
            var filter = Filter.And(filter1, filterName);

            //整理不同的查询条件
            SortDefinition<TuanActivity> sort = Sort.Descending(x => x.CreateTime).Descending(x => x.ID);

            var cout = await base.GetCollection().CountAsync(filter: filter);
            var result = new List<TuanActivity>();

            if (paging)
                result = await base.GetListAsync(filter: filter, limit: pageSize.Value, skip: (pageIndex.Value - 1) * pageSize.Value, sort: sort);
            else
                result = await base.GetListAsync(filter: filter, sort: sort);
            var dic = new Dictionary<long, List<TuanActivity>>();
            dic.Add(cout, result);
            return dic;
        }


        #region 同步方法

        public TuanActivity GetTuanActivitySync(long mallId, long Id)
        {
            return SyncRepository.GetTuanActivitySync(mallId, Id);
        }

        #endregion

        /// <summary>
        /// 根据Ids获取营销活动列表
        /// </summary>
        /// <param name="activityIds"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<TuanActivity>> DoGetActivityListByIDs(List<long> activityIds, long mallId)
        {
            var filter = Filter.Where(x => x.MallId == mallId
           && x.Status == Enum.TuanActivityStatus.Normal);
            filter = Filter.And(filter, Filter.Where(x => activityIds.Contains(x.ID)));
            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter: filter, sort: sort);
        }

        /// <summary>
        /// 获取所有营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<List<TuanActivity>> GetAllActivity(List<long> mallIds)
        {
            var filter = Filter.Where(x => mallIds.Contains(x.MallId) && x.Status == TuanActivityStatus.Normal);
            var result = await base.GetListAsync(filter);
            return result;
        }
    }
}
