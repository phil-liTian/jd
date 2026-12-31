using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.BaseRepository
{
    #region 付费会员基础仓储 - 异步
    /// <summary>
    /// 付费会员 基础仓储 - 异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MemberPro_ExtBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_MemberPro"];
        private const string dbName = "MemberPro_Ext";

        public MemberPro_ExtBaseRepositoryAsync_Mongo()
            : base(connString, dbName)
        {

        }
    }
    #endregion

    #region 付费会员基础仓储 - 同步
    /// <summary>
    /// 付费会员 基础仓储 - 同步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MemberPro_ExtBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_MemberPro"];
        private const string dbName = "MemberPro_Ext";

        public MemberPro_ExtBaseRepository_Mongo()
            : base(connString, dbName)
        {

        }
    }
    #endregion
}
