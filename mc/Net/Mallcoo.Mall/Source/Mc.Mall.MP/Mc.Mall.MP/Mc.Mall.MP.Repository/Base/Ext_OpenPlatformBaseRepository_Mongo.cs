using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    #region 开放平台基础仓储-异步

    /// <summary>
    /// 开放平台基础仓储-异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class Ext_OpenPlatformBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall"].ConnectionString;
        private static readonly string dbName = "OpenPlatform_Ext";
        /// <summary>
        /// 构造函数
        /// </summary>
        public Ext_OpenPlatformBaseRepositoryAsync_Mongo()
            : base(connString, dbName, null, null)
        {

        }
    }

    #endregion
}
