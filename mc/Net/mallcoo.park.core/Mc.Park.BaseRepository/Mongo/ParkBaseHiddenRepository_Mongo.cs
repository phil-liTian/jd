using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository.Mongo
{
    /// <summary>
    /// hidden库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ParkBaseHiddenRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = DBConfig.Park.DbName;
        private static readonly MongoSequence sequence = new MongoSequence();
        public string DatabaseName
        {
            get
            {
                return dbName;
            }
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ParkBaseHiddenRepository_Mongo()
            : base(DBConfig.Park.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }
}
