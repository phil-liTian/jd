using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BaseRepository.Mongo
{
    public  class CustomReportBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_CustomReport"].ConnectionString;
        private static readonly string dbName = "CustomReport";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public CustomReportBaseRepository_Mongo(string dbName = "CustomReport", string collectionName = null)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }




    }
}
