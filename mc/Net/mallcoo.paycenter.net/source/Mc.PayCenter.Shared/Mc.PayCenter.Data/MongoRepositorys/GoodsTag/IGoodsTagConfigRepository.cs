using Mc.PayCenter.Entity;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IGoodsTagConfigRepository : IMongoRepository<GoodsTagConfig, long>
    {
        /// <summary>
        /// 默认读取最新创建的三条数据
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<List<GoodsTagConfig>> GetLatestEffectConfig(int count = 3);
    }
}
