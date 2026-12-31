using Mc.Custom.Entity.MySQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public class DataSyncRepository_MySQL<TEntity, TKey> : BaseRepository_MySQL<TEntity, TKey>
         where TEntity : class, new()
    {
        public DataSyncRepository_MySQL(string collectionName = null) : base(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_DataSync"].ConnectionString, collectionName)
        {

        }
    }
}
