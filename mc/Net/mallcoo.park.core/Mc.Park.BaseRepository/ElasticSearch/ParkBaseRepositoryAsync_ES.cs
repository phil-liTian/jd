using Mc.Park.Entity;
using NEST.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.BaseRepository.ElasticSearch
{
    public class ParkBaseRepositoryAsync_ES<TEntity, TKey> : NESTReaderRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {

        /// <summary>        
        /// 支持的时间转字符串格式        
        /// </summary>        
        protected const string _dateTimeFormat = "yyyy-MM-ddTHH:mm:ss.000Z";

        /// <summary>        
        /// string类型的查询Name        
        /// </summary>        
        protected const string _keyword = ".keyword";


        public ParkBaseRepositoryAsync_ES(string index)
            : base(DBConfig.Es.ConnString, index)//"user"        
        {

        }
}
}