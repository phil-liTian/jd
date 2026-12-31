using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Repository
{
    /// <summary>
    /// BIBaseRepositoryConfig
    /// </summary>
    public static class BIBaseRepositoryConfig
    {
        public static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Statistics"].ConnectionString;
        public static readonly string dbName = "MallcooStatistics";
        public static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
    }

    /// <summary>
    /// BIBaseRepository_Mongo
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class BIBaseRepository_Mongo<TEntity, TKey> : MongoReaderRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public BIBaseRepository_Mongo()
            : base(BIBaseRepositoryConfig.connString, BIBaseRepositoryConfig.dbName, null, null, sequence: BIBaseRepositoryConfig.sequence)
        {

        }
    }

    /// <summary>
    /// BIBaseRepository_Mongo
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class BIBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BIBaseRepositoryAsync_Mongo()
            : base(BIBaseRepositoryConfig.connString, BIBaseRepositoryConfig.dbName, null, null, null, BIBaseRepositoryConfig.sequence)
        {

        }
    }


}
