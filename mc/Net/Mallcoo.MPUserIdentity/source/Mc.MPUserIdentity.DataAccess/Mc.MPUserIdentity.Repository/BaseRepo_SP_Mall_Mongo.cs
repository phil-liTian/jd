using MongoDB.Repository;
using Repository.IEntity;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class BaseRepo_SP_Mall_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "SP_Mall";
        private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;

        /// <summary>
        /// App配置信息
        /// </summary>
        public BaseRepo_SP_Mall_Mongo()
            : base(connString, dbName)
        { }
    }
    
}
