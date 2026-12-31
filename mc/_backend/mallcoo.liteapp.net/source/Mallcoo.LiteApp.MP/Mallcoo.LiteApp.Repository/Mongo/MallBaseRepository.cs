using Mallcoo.LiteApp.Business;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mallcoo.LiteApp.Repository.Mongo
{
    public class MallBaseRepository<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 数据库的名称
        /// </summary>
        private const string dbName = "SP_Mall";
        private static string connString = GlobalConfigContainerUtil.Instance().MongoDB_MP_SP_Mall.ConnString;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepository() : base(connString, dbName)
        {

        }
    }
}
