using MallCoo.Framework.MongoDB;
using Mc.Tuan.Util;
using Repository.IEntity;


namespace Mc.Tuan.BaseRepository
{
    /// <summary>
    /// 异步仓储
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class BaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Tuan";
        private static readonly string connString = GlobalConfigContainerUtil.Instance().MongoDB_Tuan.ConnString;

        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseRepository_Mongo()
            : base(connString, dbName, null, null)
        {

        }
    }

    public class BaseSyncRepository<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Tuan";
        private static readonly string connString = GlobalConfigContainerUtil.Instance().MongoDB_Tuan.ConnString;

        public BaseSyncRepository() : base(connString, dbName, null, null) { }
    }
}
