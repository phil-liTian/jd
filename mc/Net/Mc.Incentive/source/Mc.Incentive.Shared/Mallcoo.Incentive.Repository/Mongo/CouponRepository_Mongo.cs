using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Repository.Mongo
{
    #region 卡券系统基础仓储-异步

    /// <summary>
    /// 满增系统基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CouponRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponRepositoryAsync_Mongo()
            : base(DBConfigHelp.MongoDB_MP_Coupon, DBConfigHelp.DBName_Coupon, null, null)
        {

        }
    }

    #endregion

    #region 卡券系统基础仓储-同步

    /// <summary>
    /// 满增系统基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CouponRepository_Mongo<TEntity, TKey> : MongoRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_Coupon, DBConfigHelp.DBName_Coupon, null, null)
        {

        }
    }

    #endregion
}
