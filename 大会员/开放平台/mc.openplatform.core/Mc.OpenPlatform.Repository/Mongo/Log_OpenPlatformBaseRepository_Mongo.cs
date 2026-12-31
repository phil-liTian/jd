using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.Mongo
{
    #region 开放平台基础仓储-异步

    /// <summary>
    /// 开放平台基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Log_OpenPlatformBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Log_OpenPlatformBaseRepositoryAsync_Mongo()
            : base(DBConfigHelp.MongoDB_MP_OpenPlatform_Log, DBConfigHelp.DBName_OpenPlatform_Ext, null, null)
        {

        }
    }

    #endregion

    #region 开放平台基础仓储-同步

    /// <summary>
    /// 开放平台基础仓储-同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Log_OpenPlatformBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Log_OpenPlatformBaseRepository_Mongo()
            : base(DBConfigHelp.MongoDB_MP_OpenPlatform_Log, DBConfigHelp.DBName_OpenPlatform_Ext, null, null)
        {

        }
    }

    #endregion
}
