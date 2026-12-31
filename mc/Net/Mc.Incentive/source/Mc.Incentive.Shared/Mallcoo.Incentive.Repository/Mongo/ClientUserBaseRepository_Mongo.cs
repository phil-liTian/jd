using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Repository.Mongo
{
    public class ClientUserBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = DBConfigHelp.DBName_SP_UserCenter;
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ClientUserBaseRepository_Mongo()
            : base(System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_MP_SP_UserCenter"].ConnectionString, dbName, sequence: sequence)
        {

        }
    }
}
