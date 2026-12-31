using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.BaseRepository
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepository_Mongo()
            : base(DBConfigHelp.MongoDB_PP_Mallcoo, dbName, sequence: sequence)
        {

        }
    }
}
