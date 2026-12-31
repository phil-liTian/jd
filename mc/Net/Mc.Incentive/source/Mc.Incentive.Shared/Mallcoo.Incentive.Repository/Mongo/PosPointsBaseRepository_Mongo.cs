using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Configuration;
using Repository.IEntity;

namespace Mc.Incentive.Repository.Mongo
{
    /// <summary>
    /// 大POS盒子扫描积分数据库基础仓储-异步[只读]
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class PosPointsBaseRepositoryAsync_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public PosPointsBaseRepositoryAsync_Mongo()
            : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_PosPoints"), DBConfigHelp.DBName_PosPoints)
        {
            
        }
    }
}
