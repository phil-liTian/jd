using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.ControlSystem.Repository.YunShanFu
{
    /// <summary>
    /// 云闪付券仓储（仅刷数据工具使用）
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class YunShanFuCouponBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private const string DB_NAME = "CouponYunShanFu";

        #region 构造函数
        /// <summary>
        /// 构造函数（同一个集群，所以可以直接用 MongoDB_MP_Coupon 的配置）
        /// </summary>
        public YunShanFuCouponBaseRepository_Mongo() : base(ConfigurationManager.AppSettings["MongoDB_MP_Coupon"], DB_NAME)
        {

        }
        #endregion
    }
}
