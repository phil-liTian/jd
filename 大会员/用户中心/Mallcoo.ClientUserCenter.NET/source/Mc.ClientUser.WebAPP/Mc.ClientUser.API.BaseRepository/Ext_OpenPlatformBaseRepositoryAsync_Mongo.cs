using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.ClientUser.API.BaseRepository
{
    /// <summary>
    /// 开放平台基础仓储
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_OpenPlatformBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_OpenPlatform_Ext"];
        private static readonly string dbName = "OpenPlatform_Ext";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_OpenPlatformBaseRepositoryAsync_Mongo() : base(connString, dbName, sequence: sequence)
        {

        }
    }
}
