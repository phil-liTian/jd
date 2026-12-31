using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System.Configuration;

namespace ShoppingMall.Repository.Mongo
{
    /// <summary>
    /// 猫酷商场库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public abstract class MallBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        const string dbName = "Mallcoo";
        //const string configNode = "MongoDB_Mallcoo";
        //private static string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
        private static string connString = ConfigurationManager.AppSettings["MongoDB_Mallcoo"] ?? "";
        private static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };

        /// <summary>
        /// App配置信息
        /// </summary>
        public MallBaseRepository_Mongo()
            //: base(DBConfigHelp.MongoDB_Mallcoo, dbName)
            : base(connString, dbName, sequence: sequence)
        { }
    }
}
