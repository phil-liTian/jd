using MallCoo.Framework.MongoDB;
using Mc.CatCoupon.Repository;
using Repository.IEntity;

namespace Mc.CatCoupon.ClientApp.Repository
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallSPBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Mall";
        private static readonly MongoSequence sequence = new MongoSequence();// { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPBaseRepository_Mongo()
             : base(DBConfigHelp.MongoDB_MP_SP_Mall, dbName, sequence: sequence)
        //: base("mongodb://218.244.136.30:27018/", dbName, null, null, sequence)
        {

        }
    }
}
