using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.Park.Entity;

namespace Mc.Park.BaseRepository.Mongo
{
    /// <summary>
    /// 订单日志备份库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ExtParkBaseRepository_Backup_Mongo<TEntity, TKey> : MongoBaseRepository<TEntity, TKey>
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
        public ExtParkBaseRepository_Backup_Mongo()
            : base(DBConfig.ParkBackup.ConnString, dbName, null, null, sequence: sequence)
        {

        }
    }
}
