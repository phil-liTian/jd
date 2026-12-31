using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    #region 券中心基础仓储 - 异步
    /// <summary>
    /// 券中心基础仓储 - 异步
    /// </summary>
    /// <typeparam name="TEntity">实体类型</typeparam>
    /// <typeparam name="TKey">实体主键类型</typeparam>
    public class CouponCenterRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private const string DB_NAME = "CouponCenter";

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponCenterRepositoryAsync_Mongo() : base(ConfigurationManager.AppSettings["MongoDB_CouponCenter"], DB_NAME)
        {

        }
        #endregion
    }
    #endregion
}
