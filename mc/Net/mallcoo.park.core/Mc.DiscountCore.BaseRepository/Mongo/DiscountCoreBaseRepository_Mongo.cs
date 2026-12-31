using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.BaseRepository.Mongo
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class DiscountCoreBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
         where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Discount";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public DiscountCoreBaseRepository_Mongo()
            : base(DBConfig.Discount.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }
}
