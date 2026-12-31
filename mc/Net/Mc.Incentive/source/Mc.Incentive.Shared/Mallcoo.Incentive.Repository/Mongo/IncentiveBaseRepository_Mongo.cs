using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Configuration;
using Repository.IEntity;

namespace Mc.Incentive.Repository.Mongo
{
    #region 满增系统基础仓储-异步

    /// <summary>
    /// 满增系统基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class IncentiveBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public IncentiveBaseRepositoryAsync_Mongo()
            : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_Incentive"), DBConfigHelp.DBName_Incentive, null, null)
        {
            
        }
    }

    #endregion

    #region 满增系统基础仓储-同步

    /// <summary>
    /// 满增系统基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class IncentiveBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public IncentiveBaseRepository_Mongo()
            : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_Incentive"), DBConfigHelp.DBName_Incentive, null, null)
        {

        }
    }

    #endregion
}
