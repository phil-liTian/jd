using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MQ;
using Mc.Custom.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.MQ
{
    public class CustomMQRecordLogBusiness<TEntity> : BaseBusiness
    {
        private static CustomMQRecordLogRepository<TEntity> customMQRecordLogRepostory => RepositoryContainer.Resolve<CustomMQRecordLogRepository<TEntity>>();
        public static async Task Save(CustomMQRecordLog<TEntity> entity)
        {
            entity.CreateTime = DateTime.Now;
            await customMQRecordLogRepostory.InsertAsync(entity);
        }

        public static async Task SaveList(IEnumerable<CustomMQRecordLog<TEntity>> entitys)
        {
            //存储到数据库
            await customMQRecordLogRepostory.InsertBatchAsync(entitys);
        }
    }
}
