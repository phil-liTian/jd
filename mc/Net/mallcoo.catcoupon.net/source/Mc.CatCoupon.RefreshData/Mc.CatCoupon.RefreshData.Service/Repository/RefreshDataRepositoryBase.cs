using MallCoo.Framework.MongoDB;
using Mc.CatCoupon.Repository;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.CatCoupon.RefreshData.Repository
{
    /// <summary>
    /// 刷数据专用仓储基类：指向刷数据目标库，库名取 appsettings 的
    /// MongoDB_MP_CatCoupon.DbName（默认 CatCoupon，如测试库 CatCouponRDTest）。
    /// 与业务仓储隔离，避免改动共享的 CatCouponBaseRepositoryAsync_Mongo 影响其它应用。
    /// </summary>
    public class RefreshDataRepositoryBase<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public RefreshDataRepositoryBase()
            : base(DBConfigHelp.MongoDB_MP_CatCoupon, DBConfigHelp.MongoDB_MP_CatCoupon_DbName)
        {
        }

        /// <summary>
        /// 取全表最小主键的字符串形式（走主库，利用_id索引，limit 1；空表返回null）
        /// </summary>
        public async Task<string?> GetMinIdStringAsync()
        {
            var list = await GetListAsync(Filter.Empty, Projection.Include(x => x.ID), Sort.Ascending(x => x.ID), 1, 0, null, ReadPreference.Primary);
            return list.Count == 0 ? null : list[0].ID!.ToString();
        }

        /// <summary>
        /// 取全表最大主键的字符串形式（走主库，利用_id索引，limit 1；空表返回null）
        /// </summary>
        public async Task<string?> GetMaxIdStringAsync()
        {
            var list = await GetListAsync(Filter.Empty, Projection.Include(x => x.ID), Sort.Descending(x => x.ID), 1, 0, null, ReadPreference.Primary);
            return list.Count == 0 ? null : list[0].ID!.ToString();
        }
    }
}
