using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Configuration;
using Repository.IEntity;

namespace Mc.Incentive.Repository.Mongo
{
    #region 满增系统大数据基础仓储-异步

    /// <summary>
    /// 满增系统大数据基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_IncentiveBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_IncentiveBaseRepositoryAsync_Mongo()
            : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_Incentive_Ext"), DBConfigHelp.DBName_Incentive_Ext, null, null)
        {
            
        }
    }

    #endregion

    #region 满增系统大数据基础仓储-同步

    /// <summary>
    /// 满增系统大数据基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_IncentiveBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_IncentiveBaseRepository_Mongo()
            : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_Incentive_Ext"), DBConfigHelp.DBName_Incentive_Ext, null, null)
        {
            
        }
    }

    #endregion
}
