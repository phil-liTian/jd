using System.Configuration;
using MallCoo.Framework.MongoDB;
using Repository.IEntity;

namespace Mc.CardVoucher.Repository.MongoHidden
{
    /// <summary>
    /// 卡券基础仓储-异步[数据量大的表专用]【隐藏节点】
    /// </summary>
    public class Ext_CardVoucherBaseRepositoryAsync_Mongo_Hidden<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "Coupon_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_CardVoucherBaseRepositoryAsync_Mongo_Hidden()
            : base(ConfigurationManager.AppSettings["MongoDB_MP_Coupon_Ext_Hidden"], dbName)
        {

        }
    }
}
