using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mallcoo.Mall.BaseRepository
{
    /// <summary>
    /// 基础信息库【异步】
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallSPBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPBaseRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }


    /// <summary>
    /// 基础信息库【同步】
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallSPBaseRepositorySync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPBaseRepositorySync_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }


}
