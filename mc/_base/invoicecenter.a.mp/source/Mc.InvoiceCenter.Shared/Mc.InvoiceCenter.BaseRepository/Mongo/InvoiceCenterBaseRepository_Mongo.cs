using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.BaseRepository.Mongo
{
    /// <summary>
    /// 发票中心仓储层
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class InvoiceCenterBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_InvoiceCenter"].ConnectionString;
        private static readonly string dbName = "SP_InvoiceCenter";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public InvoiceCenterBaseRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }
}
