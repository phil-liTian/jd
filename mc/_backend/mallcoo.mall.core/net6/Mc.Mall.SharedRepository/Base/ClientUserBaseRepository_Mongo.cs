using MallCoo.Framework.MongoDB;

using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ClientUserBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_UserCenter"];
        private static readonly string dbName = "SP_UserCenter";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ClientUserBaseRepository_Mongo()
            : base(connString, dbName, null, null , sequence:sequence)
        {

        }
    }
}
