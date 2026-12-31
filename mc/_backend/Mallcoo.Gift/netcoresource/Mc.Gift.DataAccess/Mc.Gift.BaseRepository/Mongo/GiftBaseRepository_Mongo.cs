using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.BaseRepository.Mongo
{
    /// <summary>
    /// 礼品基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class GiftBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {

        /// <summary>
        /// 数据库的名称
        /// </summary>
        // private const string dbName = "SP_Gift";

        /// <summary>
        /// 构造函数
        /// </summary>
        public GiftBaseRepository_Mongo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {

        }

    }
}
