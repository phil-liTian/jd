using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.BaseRepository.Mongo
{
    public  class ExtRedeemBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 数据库的名称
        /// </summary>
        private const string dbName = "SP_Gift_Ext";

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExtRedeemBaseRepository_Mongo() : base(DBConfigHelp.MongoDB_MP_Gift, dbName)
        {

        }
    }
}
