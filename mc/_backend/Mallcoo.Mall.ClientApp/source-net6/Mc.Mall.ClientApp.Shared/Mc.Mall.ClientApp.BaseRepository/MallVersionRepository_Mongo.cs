using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.BaseRepository
{
    public class MallVersionRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "MallcooVersion";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "_Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallVersionRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_SP_Mall, dbName, sequence: sequence)
        {

        }
    }
}
