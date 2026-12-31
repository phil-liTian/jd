using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ExtContentBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MongoDB_SP_Mall_Ext"];
        private static readonly string dbName = "SP_Content_Ext";
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExtContentBaseRepository_Mongo()
            : base(connString, dbName, null, null, null, sequence)
        {

        }
    }
}
