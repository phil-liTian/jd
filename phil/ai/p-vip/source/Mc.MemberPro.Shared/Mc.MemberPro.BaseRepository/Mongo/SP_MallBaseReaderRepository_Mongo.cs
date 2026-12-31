using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.BaseRepository.Mongo
{
    #region SP_Mall 数据库仓储 - 异步
    /// <summary>
    /// SP_Mall 数据库仓储 - 异步
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class SP_MallBaseReaderRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["MongoDB_MP_SP_Mall"];
        private static readonly string dbName = "SP_Mall";

        /// <summary>
        /// 构造函数
        /// </summary>
        public SP_MallBaseReaderRepositoryAsync_Mongo() : base(connString, dbName)
        {

        }
    }
    #endregion

    #region SP_Mall 数据库仓储 - 同步
    #endregion
}
