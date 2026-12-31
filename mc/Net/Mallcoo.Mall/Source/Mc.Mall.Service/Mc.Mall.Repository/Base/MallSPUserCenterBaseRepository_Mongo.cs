using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.Base
{
    public class MallSPUserCenterBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
        private static readonly string dbName = "SP_UserCenter";

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPUserCenterBaseRepository_Mongo()
             : base(connString, dbName, null, null)
        {

        }
    }
}
