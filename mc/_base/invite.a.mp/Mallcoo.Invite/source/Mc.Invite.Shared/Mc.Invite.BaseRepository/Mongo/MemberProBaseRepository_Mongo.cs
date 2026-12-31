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
    /// Incentive_Ext数据库  【已废弃】
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MemberProBaseRepository_Mongo<TEntity, TKey> : MongoRepositoryAsync<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["MongoDB_MemberPro"].ConnectionString;
        private static readonly string dbName = "MemberPro";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberProBaseRepository_Mongo(string dbName = "MemberPro")
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }
}
