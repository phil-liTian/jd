using NEST.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.BaseRepository.ElasticSearch
{
    /// <summary>
    /// 基础信息库
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class ClientUserBaseRepository_ES<TEntity, TKey> :NESTReaderRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        /// <summary>
        /// 支持的时间转字符串格式
        /// </summary>
        protected const string _dateTimeFormat = "yyyy-MM-ddTHH:mm:ss.000Z";
        /// <summary>
        /// string类型的查询Name
        /// </summary>
        protected const string _keyword = ".keyword";

        private static readonly string connString = System.Configuration.ConfigurationManager.AppSettings["ESDB_MP"];

        /// <summary>
        /// 构造函数
        /// </summary>
        public ClientUserBaseRepository_ES()
            : base(connString:connString)
        {

        }
    }
}
