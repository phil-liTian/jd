using MallCoo.Framework.MongoDB;
using Mc.DiscountCore.BaseRepository;
using Mc.Park.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Discount.BaseRepository.Mongo
{
    public class ExtDiscountBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
         where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park_Ext";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExtDiscountBaseRepository_Mongo()
            : base(DBConfig.ParkExt.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }
}
