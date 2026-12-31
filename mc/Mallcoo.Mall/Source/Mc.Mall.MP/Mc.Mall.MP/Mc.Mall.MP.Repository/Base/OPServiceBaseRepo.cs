using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{

    public class OPServiceBaseRepo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
    where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_OPService"].ConnectionString;
        private static readonly string dbName = "SP_OPService";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public OPServiceBaseRepo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }
}
