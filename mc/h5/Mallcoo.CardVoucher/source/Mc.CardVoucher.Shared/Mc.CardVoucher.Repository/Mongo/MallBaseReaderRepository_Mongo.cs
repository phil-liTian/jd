using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    #region 猫酷主库仓储-异步

    /// <summary>
    /// 猫酷主库仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Mall";

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepositoryAsync_Mongo()
            : base(ConfigurationManager.AppSettings["MongoDB_MP_SP_Mall"], dbName)
        {

        }
    }

    #endregion

    #region 猫酷主库仓储-同步

    /// <summary>
    /// 猫酷主库仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Mall";

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallBaseRepository_Mongo()
            : base(ConfigurationManager.AppSettings["MongoDB_MP_SP_Mall"], dbName)
        {

        }
    }

    #endregion
}
