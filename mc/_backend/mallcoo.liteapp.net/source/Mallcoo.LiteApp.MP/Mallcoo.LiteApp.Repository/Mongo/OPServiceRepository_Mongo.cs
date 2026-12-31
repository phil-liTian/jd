using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mallcoo.LiteApp.Repository.Mongo
{
    public class OPServiceRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 数据库的名称
        /// </summary>
        private const string dbName = "SP_OPService";

        /// <summary>
        /// 构造函数
        /// </summary>
        public OPServiceRepository_Mongo() : base(DBConfigHelp.MongoDB_MP_OPService, dbName)
        {

        }
    }
}
