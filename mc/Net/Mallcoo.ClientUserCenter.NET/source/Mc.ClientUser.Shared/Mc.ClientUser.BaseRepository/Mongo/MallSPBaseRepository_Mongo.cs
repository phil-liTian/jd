using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.ClientUser.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallSPBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();// { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPBaseRepository_Mongo()
            : base(connString, dbName, null , null ,null, sequence)
        {

        }
    }
}
