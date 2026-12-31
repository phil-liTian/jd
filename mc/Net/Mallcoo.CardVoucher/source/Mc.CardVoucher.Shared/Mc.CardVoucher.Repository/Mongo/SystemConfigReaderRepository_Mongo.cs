using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    /// <summary>
    ///  关于系统的一些配置,异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class SystemConfigRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
         where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Config";

        public SystemConfigRepositoryAsync_Mongo() : base(ConfigurationManager.AppSettings["MongoDB_Config_Mallcoo"], dbName)
        {

        }
    }


    /// <summary>
    ///  关于系统的一些配置,同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class SystemConfigRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
         where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Config";

        public SystemConfigRepository_Mongo() : base(ConfigurationManager.AppSettings["MongoDB_Config_Mallcoo"], dbName)
        {

        }
    }
}
