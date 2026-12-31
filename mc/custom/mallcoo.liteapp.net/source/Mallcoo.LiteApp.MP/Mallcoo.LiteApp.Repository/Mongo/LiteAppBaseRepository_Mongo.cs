using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mallcoo.LiteApp.Repository.Mongo
{
    public class LiteAppBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 数据库的名称
        /// </summary>
        private const string dbName = "LiteApp";

        /// <summary>
        /// 构造函数
        /// </summary>
        public LiteAppBaseRepository_Mongo() : base(DBConfigHelp.MongoDB_MP_LiteApp, dbName)
        {

        }
    }
}
