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
    public class CouponExtBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponExtBaseRepositoryAsync_Mongo()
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
    public class CouponExtBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponExtBaseRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_CatCoupon, dbName, null, null)
        {

        }
    } 

    #endregion
}
