using MallCoo.Framework.MongoDB;
using Mc.Invite.Entity.Invite;
using MongoDB.Driver;
using Repository.IEntity;

namespace Mc.Invite.BaseRepository.Mongo
{
    public class CustomBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="options"></param>
        public CustomBaseRepository_Mongo(MongoClientOptions options) : base(options)
        {
        }
    }
}
