using NEST.Repository;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 带参二维码ES
    /// </summary>
    /// <typeparam name="TEntity">实体</typeparam>
    /// <typeparam name="TKey">实体主键</typeparam>
    public class PQRScanRecordBaseRepo_ES<TEntity, TKey> : NESTReaderRepositoryAsync<TEntity, TKey> where TEntity : class, IEntity<TKey>, new()
    {
        private static readonly string connString = System.Configuration.ConfigurationManager.ConnectionStrings["ESDB_MP"].ConnectionString;
        public PQRScanRecordBaseRepo_ES():base(connString: connString)
        {

        }
    }
}
