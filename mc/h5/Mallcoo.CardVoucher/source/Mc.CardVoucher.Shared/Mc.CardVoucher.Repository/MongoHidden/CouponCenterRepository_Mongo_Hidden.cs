using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.MongoHidden
{
    public class CouponCenterRepository_MongoAsync_Hidden<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private const string DB_NAME = "CouponCenter";

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponCenterRepository_MongoAsync_Hidden() : base(ConfigurationManager.AppSettings["MongoDB_CouponCenter_Hidden"], DB_NAME)
        {

        }
        #endregion
    }
}
