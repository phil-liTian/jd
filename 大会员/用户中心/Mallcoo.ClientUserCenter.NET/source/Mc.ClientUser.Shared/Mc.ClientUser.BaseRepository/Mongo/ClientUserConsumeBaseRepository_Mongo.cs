using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.ClientUser.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ClientUserConsumeBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_UserCenter_Consume"];
        private static readonly string dbName = "SP_UserCenter";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ClientUserConsumeBaseRepository_Mongo()
            : base(connString, dbName, null, null ,null,sequence)
        {
            
        }
    }
}
