using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IGoodsInfoRepository))]
    public class GoodsInfoRepository : BaseRepository_Mongo<GoodsInfo, long>, IGoodsInfoRepository
    {
        class GoodsInfoRepositorySync : BaseSyncRepository<GoodsInfo, long>
        {
            public List<GoodsInfo> GetGoodsInfosSync(long tuanId)
            {
                if (tuanId < 0)
                    return null;
                var filter = Filter.Eq(t => t.TuanId, tuanId);
                return base.GetList(filter);
            }
        }

        GoodsInfoRepositorySync _syncRepository = null;
        GoodsInfoRepositorySync SyncRepository
        {
            get
            {
                if (_syncRepository == null)
                {
                    lock (this)
                    {
                        if (_syncRepository == null)
                            _syncRepository = new GoodsInfoRepositorySync();
                    }
                }
                return _syncRepository;
            }
        }

        /// <summary>
        /// 查询商品列表
        /// 2021年12月31日13:59:48 商品展示按照添加事件来
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<List<GoodsInfo>> GetGoodsInfosAsync(long tuanId)
        {
            var filter = Filter.Eq(i => i.TuanId, tuanId);
            var sort = Sort.Ascending(i => i.ID);
            return await base.GetListAsync(filter, sort: sort);
        }

        /// <summary>
        /// 获取所有的goods
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public async Task<List<GoodsInfo>> GetAllGoodsInfo(List<long> tuanIds)
        {
            var filter = Filter.In(i => i.TuanId, tuanIds);
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 同步获取商品信息
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public List<GoodsInfo> GetGoodsInfosSync(long tuanId)
        {
            return SyncRepository.GetGoodsInfosSync(tuanId);
        }
    }
}
