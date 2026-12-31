using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class CustomMQRecordLogRepository<TEntity> : CustomBaseRepository_Mongo<CustomMQRecordLog<TEntity>, long>
    {
        public CustomMQRecordLogRepository() : base(collectionName: "CustomMQRecordLog")
        {

        }
    }
}
