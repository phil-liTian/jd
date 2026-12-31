
using MallCoo.Framework.MongoDB;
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
    public class Ext_OpenPlatformBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Mall"];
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
