using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    #region 项目版猫酷主库仓储--异步【只读】

    /// <summary>
    /// 项目版猫酷主库仓储--异步【只读】
    /// </summary>
    public class PP_MallBaseRepositoryAsync_Mango<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public PP_MallBaseRepositoryAsync_Mango()
            : base(ConfigurationManager.AppSettings["MongoDB_PP_Mallcoo"], dbName , sequence: sequence)
        {

        }
    }

    #endregion

    #region 项目版猫酷主库仓储--同步【只读】

    /// <summary>
    /// 项目版猫酷主库仓储--同步【只读】
    /// </summary>
    public class PP_MallBaseRepository_Mango<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Mallcoo";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public PP_MallBaseRepository_Mango()
            : base(ConfigurationManager.AppSettings["MongoDB_PP_Mallcoo"], dbName, sequence: sequence)
        {

        }
    }

    #endregion
}
