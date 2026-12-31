using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    #region 卡券基础仓储-异步

    /// <summary>
    /// 卡券基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CardVoucherBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        protected const string DB_NAME = "Coupon";
        protected const string CONNECTION_NAME = "MongoDB_MP_Coupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CardVoucherBaseRepositoryAsync_Mongo()
            : base(System.Configuration.ConfigurationManager.AppSettings[CONNECTION_NAME], DB_NAME)
        {

        }
    } 

    #endregion

    #region 卡券基础仓储-同步

    /// <summary>
    /// 卡券基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CardVoucherBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon";

        /// <summary>
        /// 构造函数
        /// </summary>
        public CardVoucherBaseRepository_Mongo()
            : base(System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_Coupon"], dbName, null, null)
        {

        }
    } 

    #endregion
}
