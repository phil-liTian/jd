using MallCoo.Framework.MongoDB;
using Mc.Tuan.Util;
using Repository.IEntity;

namespace Mc.Tuan.BaseRepository.Mongo
{
    public class BaseRepository_Mongo_Sync<TEntity,TKey>: MongoBaseRepository<TEntity,TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Tuan";
        private static readonly string connString = GlobalConfigContainerUtil.Instance().MongoDB_Tuan.ConnString;
        public BaseRepository_Mongo_Sync() : base(connString, dbName)
        {
        }
    }
}
