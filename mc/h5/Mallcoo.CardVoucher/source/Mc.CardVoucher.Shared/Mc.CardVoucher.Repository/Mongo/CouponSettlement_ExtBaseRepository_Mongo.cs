using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Repository.Mongo
{
    /// <summary>
    /// 卡券结算 基础仓储
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class CouponSettlement_ExtBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_CouponSettlement"];
        private const string dbName = "CouponSettlement";

        public CouponSettlement_ExtBaseRepository_Mongo()
            : base(connString, dbName)
        {

        }
    }
}
