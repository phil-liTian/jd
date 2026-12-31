using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.Mongo
{
    /// <summary>
    /// 卡券基础仓储-异步[数据量大的表专用]
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_CardVoucherBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_CardVoucherBaseRepositoryAsync_Mongo()
            : base(ConfigurationManager.AppSettings["MongoDB_MP_Coupon_Ext"], dbName)
        {

        }
    }

    /// <summary>
    /// 同步仓储
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_CardVoucherBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_CardVoucherBaseRepository_Mongo()
            : base(ConfigurationManager.AppSettings["MongoDB_MP_Coupon_Ext"], dbName)
        {

        }
    }
}
