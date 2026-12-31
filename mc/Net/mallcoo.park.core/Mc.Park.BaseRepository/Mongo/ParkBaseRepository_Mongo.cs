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
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ParkBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park";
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
        public ParkBaseRepository_Mongo()
            : base(DBConfig.Park.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }

    /// <summary>
    /// 用于需要指定表名的基类
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ParkBaseRepositoryByCollectionName_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
    where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park";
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
        public ParkBaseRepositoryByCollectionName_Mongo(string collectionName)
            : base(DBConfig.Park.ConnString, dbName, collectionName, null, sequence: sequence)
        {

        }
    }

    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ParkBaseRepositoryHidden_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park";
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
        public ParkBaseRepositoryHidden_Mongo()
            : base(DBConfig.ParkHidden.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }


    /// <summary>
    /// 用于需要指定表名的基类
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ParkBaseRepositoryHistoryByCollectionName_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
    where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park";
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
        public ParkBaseRepositoryHistoryByCollectionName_Mongo(string collectionName)
            : base(DBConfig.ParkHistory.ConnString, dbName, collectionName, null, sequence: sequence)
        {

        }
    }

}
