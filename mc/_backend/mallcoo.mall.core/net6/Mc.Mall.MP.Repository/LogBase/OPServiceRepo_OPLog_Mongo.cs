using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.LogBase
{
    public class OPServiceRepo_OPLog_Mongo<TEntity, TKey> : OPServiceBaseRepo<TEntity, TKey>
        where TEntity : class, IEntity<TKey>, new()
    {
    }
}
