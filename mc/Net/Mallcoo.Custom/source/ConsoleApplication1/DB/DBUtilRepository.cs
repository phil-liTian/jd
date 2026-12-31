using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.DB
{
    public class CustomUtilRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        private static readonly string dbName = "SP_Custom";

        public CustomUtilRepostory() : base(connString, dbName, null, null, null, sequence)
        {


        }
    }

    public class OtherUtilRepostory<TEntity> : MongoRepositoryAsync<TEntity, long> where TEntity : class, IEntity<long>, new()
    {
        private static readonly MongoSequence sequence = new MongoSequence();
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_InnerAuth"].ConnectionString;
        private static readonly string dbName = "InnerAuth";

        public OtherUtilRepostory() : base(connString, dbName, null, null, null, sequence)
        {


        }
    }
}
