using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Configuration;
using Repository.IEntity;

namespace Mc.Incentive.Repository.Mongo
{
    /// <summary>
    /// 标准版基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class MallSPBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = DBConfigHelp.DBName_SP_Mall;
        private static readonly MongoSequence sequence = new MongoSequence();

        /// <summary>
        /// 构造函数
        /// </summary>
        public MallSPBaseRepository_Mongo()
             : base(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetConnectionString("MongoDB_MP_SP_Mall"), dbName, sequence: sequence)
        {
            
        }
    }
}
