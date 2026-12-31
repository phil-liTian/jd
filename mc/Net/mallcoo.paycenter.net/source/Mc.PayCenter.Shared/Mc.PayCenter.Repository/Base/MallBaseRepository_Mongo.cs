namespace Mc.PayCenter.Repository
{
    //public static class MallBaseRepositoryConfig
    //{
    //    //public static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mall"].ConnectionString;
    //    public static readonly string connString = ConfigContainer.PP_Mall_Mogodb_ConnectString;//
    //    public static readonly string dbName = "Mallcoo";
    //    public static readonly MongoSequence sequence = new MongoSequence() { SequenceName = "Sequence", CollectionName = "CollectionName", IncrementID = "IncrementID" };
    //}

    ///// <summary>
    ///// 基础信息库
    ///// </summary>
    ///// <typeparam name="TEntity"></typeparam>
    ///// <typeparam name="TKey"></typeparam>
    //public class MallBaseRepository_Mongo<TEntity, TKey> : MongoReaderRepository<TEntity, TKey>
    //    where TEntity : class, IEntity<TKey>, new()
    //{

    //    /// <summary>
    //    /// 构造函数
    //    /// </summary>
    //    public MallBaseRepository_Mongo()
    //        : base(MallBaseRepositoryConfig.connString, MallBaseRepositoryConfig.dbName, null, null,null,MallBaseRepositoryConfig.sequence)
    //    {

    //    }
    //}

    ///// <summary>
    ///// 基础信息库
    ///// </summary>
    ///// <typeparam name="TEntity"></typeparam>
    ///// <typeparam name="TKey"></typeparam>
    //public class MallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
    //    where TEntity : class, IEntity<TKey>, new()
    //{
    //    /// <summary>
    //    /// 构造函数
    //    /// </summary>
    //    public MallBaseRepositoryAsync_Mongo()
    //        : base(MallBaseRepositoryConfig.connString, MallBaseRepositoryConfig.dbName, null, null,null, MallBaseRepositoryConfig.sequence)
    //    {

    //    }
    //}
}
