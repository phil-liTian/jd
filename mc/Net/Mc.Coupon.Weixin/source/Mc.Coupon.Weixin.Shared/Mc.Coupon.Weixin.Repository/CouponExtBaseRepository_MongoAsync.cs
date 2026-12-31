using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Repository
{
    /// <summary>
    /// 券表扩展基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CouponExtBaseRepository_MongoAsync<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_MP_Coupon"].ConnectionString;
        private static readonly string dbName = "Coupon_Ext";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponExtBaseRepository_MongoAsync()
            : base(connString, dbName, sequence: sequence)
        {

        }
    }
}
