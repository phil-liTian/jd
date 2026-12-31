using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CatCoupon.Repository.Mongo
{
    #region 猫管家发券基础仓储-异步

    /// <summary>
    /// 猫管家发券基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CatCouponBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "CatCoupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatCouponBaseRepositoryAsync_Mongo()
            : base(DBConfigHelp.MongoDB_MP_CatCoupon, dbName)
        {

        }
    }

    #endregion

    #region 猫管家发券基础仓储-同步

    /// <summary>
    /// 猫管家发券基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CatCouponBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "CatCoupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CatCouponBaseRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_CatCoupon, dbName, null, null)
        {

        }
    } 

    #endregion
}
