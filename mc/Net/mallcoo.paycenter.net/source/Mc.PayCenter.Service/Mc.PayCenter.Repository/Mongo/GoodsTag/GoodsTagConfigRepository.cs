using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.Mongo
{
    [DependencyIoc(typeof(IGoodsTagConfigRepository))]
    public class GoodsTagConfigRepository : PayCenterBaseRepository<GoodsTagConfig, long>, IGoodsTagConfigRepository
    {
        /// <summary>
        /// 默认读取最新创建的三条数据
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<List<GoodsTagConfig>> GetLatestEffectConfig(int count=3)
        {
            DateTime nowTime = DateTime.Now;
            var filter = Filter.Where(l => l.Status== Enum.BaseConfigStatus.Normal && l.BeginTime<=nowTime && l.EndTime>nowTime);
            var sort = Sort.Descending(nameof(GoodsTagConfig.ID));
            return await GetListAsync(filter,null, sort, 3,0);
        }
    }
}
