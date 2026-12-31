using Mc.Custom.Entity.MySQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MySQL
{
    public class CustomBaseRepository_MySQL<TEntity, TKey> : BaseRepositoryWithDelete_MySQL<TEntity, TKey>
         where TEntity : BaseMySQLEntity<TKey>, new()
    {
        public CustomBaseRepository_MySQL(string collectionName = null) : base(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString, collectionName)
        {

        }
    }
}
