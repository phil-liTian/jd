using MongoDB.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库 【已废弃】
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ExtCustomBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_SP_Mall_Ext"].ConnectionString;
        private static readonly string dbName = "SP_Custom_Ext";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExtCustomBaseRepository_Mongo()
            : base(connString, dbName, null, null, null,sequence)
        {

        }
    }
}
