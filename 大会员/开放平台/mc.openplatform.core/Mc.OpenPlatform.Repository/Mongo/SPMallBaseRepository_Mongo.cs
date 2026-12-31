using MallCoo.Framework.MongoDB;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Repository.Mongo
{
    /// <summary>
    /// 标准版猫酷主库仓储-异步
    /// </summary>
    public class SPMallBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public SPMallBaseRepositoryAsync_Mongo()
            : base(DBConfigHelp.MongoDB_MP_SP_Mall, DBConfigHelp.DBName_SPMall)
        {

        }
    }
}
