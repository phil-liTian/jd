namespace Mc.Tuan.BaseRepository
{
    //#region 猫酷主库仓储-异步【只读】

    ///// <summary>
    ///// 猫酷主库仓储-异步【只读】
    ///// </summary>
    ///// <typeparam name="TEntity"></typeparam>
    ///// <typeparam name="TKey"></typeparam>
    //public class MallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
    //    where TEntity : class, IEntity<TKey>, new()
    //{
    //    private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
    //    private static readonly string dbName = "SP_Mall";

    //    /// <summary>
    //    /// 构造函数
    //    /// </summary>
    //    public MallBaseRepositoryAsync_Mongo()
    //        : base(connString, dbName, null, null)
    //    {

    //    }
    //}

    //#endregion

    //#region 猫酷主库仓储-异步【只读】

    ///// <summary>
    ///// 猫酷商场库仓储-异步【只读】
    ///// </summary>
    ///// <typeparam name="TEntity"></typeparam>
    ///// <typeparam name="TKey"></typeparam>
    //public class MallcooBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
    //    where TEntity : class, IEntity<TKey>, new()
    //{
    //    private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_Mallcoo"].ConnectionString;
    //    private static readonly string dbName = "Mallcoo";

    //    /// <summary>
    //    /// 构造函数
    //    /// </summary>
    //    public MallcooBaseRepositoryAsync_Mongo()
    //        : base(connString, dbName, null, null)
    //    {

    //    }
    //}

    //#endregion

}
