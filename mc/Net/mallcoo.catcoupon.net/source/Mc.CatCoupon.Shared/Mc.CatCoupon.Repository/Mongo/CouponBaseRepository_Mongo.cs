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
    public class CouponBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponBaseRepositoryAsync_Mongo()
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
    public class CouponBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponBaseRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_CatCoupon, dbName, null, null)
        {

        }
    } 

    #endregion
}
