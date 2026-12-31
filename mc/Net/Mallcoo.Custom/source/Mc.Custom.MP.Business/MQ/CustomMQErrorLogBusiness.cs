using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MQ;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.MQ
{
    public class CustomMQErrorLogBusiness : BaseBusiness
    {
        private static MLong_CustomRepostory<CustomMQErrorLog> customMQErrorLogRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomMQErrorLog>>();
        public static async Task Log(CustomMQErrorLog entity)
        {
            entity.CreateTime = DateTime.Now;
            await customMQErrorLogRepostory.InsertAsync(entity);
        }
    }
}
