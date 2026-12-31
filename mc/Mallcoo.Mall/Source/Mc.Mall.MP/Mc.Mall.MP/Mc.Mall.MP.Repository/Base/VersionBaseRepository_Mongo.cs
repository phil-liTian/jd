using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 版本基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class VersionBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mall"].ConnectionString;
        private static readonly string dbName = "MallcooVersion";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "_Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public VersionBaseRepository_Mongo()
            : base(connString, dbName, null , null , null, sequence)
        {

        }
    }
}
