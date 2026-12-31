using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.ClientUser.BaseRepository.Mongo
{
    public class MallBaseOcrRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MallcooOCR"];
        private static readonly string dbName = "MallcooOCR";
        private static readonly MongoSequence sequence = new MongoSequence();// { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseOcrRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseOcrRepository_Mongo(string collectionName)
            : base(connString, dbName, collectionName, null, null, sequence)
        {

        }
    }
}
