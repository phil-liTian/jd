using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Repository
{
    public static class MallBaseRepositoryConfig
    {
        public static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        public static readonly string dbName = "Mallcoo";
        public static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
    }

    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallBaseRepository_Mongo<TEntity, TKey> : MongoReaderRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepository_Mongo()
            : base(MallBaseRepositoryConfig.connString, MallBaseRepositoryConfig.dbName, null, null, sequence: MallBaseRepositoryConfig.sequence)
        {

        }
    }

    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepositoryAsync_Mongo()
            : base(MallBaseRepositoryConfig.connString, MallBaseRepositoryConfig.dbName, null, null, null, MallBaseRepositoryConfig.sequence)
        {

        }
    }
}
