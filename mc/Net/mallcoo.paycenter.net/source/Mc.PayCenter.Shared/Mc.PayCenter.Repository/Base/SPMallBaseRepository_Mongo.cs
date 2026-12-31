using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Config;
using Repository.IEntity;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class SPMallBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        //private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        private static readonly string connString = ConfigContainer.SpMall_Mongodb_ConnectString;

        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();// { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public SPMallBaseRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {
        }
    }

    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class SPMallBaseRepository_MongoAsync<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        //private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        private static readonly string connString = ConfigContainer.SpMall_Mongodb_ConnectString;

        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();// { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public SPMallBaseRepository_MongoAsync()
            : base(connString, dbName, null, null, null, sequence)
        {
        }
    }

}