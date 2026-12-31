using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;
using Repository.IEntity;

namespace Mc.Park.BaseRepository.Mongo
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ExtParkBaseRepository_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string dbName = "SP_Park_Ext";
        private static readonly MongoSequence sequence = new MongoSequence();
        public string DatabaseName
        {
            get
            {
                return dbName;
            }
        }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ExtParkBaseRepository_Mongo()
            : base(DBConfig.ParkExt.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }
}
