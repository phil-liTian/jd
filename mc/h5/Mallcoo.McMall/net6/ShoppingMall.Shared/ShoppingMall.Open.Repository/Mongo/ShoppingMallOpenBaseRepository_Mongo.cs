using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System.Configuration;

namespace ShoppingMall.Open.Repository
{
    /// <summary>
    /// 电商库开发库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ShoppingMallOpenBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "MallcooShoppingMallOpen";
        //const string configNode = "MongoDB_MallcooShoppingMall";
        private static string connString = ConfigurationManager.AppSettings["MongoDB_Mallcoo"]?? "";// System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
        /// <summary>
        /// App配置信息
        /// </summary>
        public ShoppingMallOpenBaseRepository_Mongo()
            : base(connString,dbName,sequence:sequence)
        { }
    }
}
