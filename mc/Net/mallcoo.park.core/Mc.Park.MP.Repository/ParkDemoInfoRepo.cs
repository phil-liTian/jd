using Mallcoo.BzLog.AOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkDemoInfoRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.ParkDemoInfo, long>
    {
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.ParkDemoInfo")]
        public async Task UpdateAsync(long id, Mc.Park.Entity.ParkDemoInfo entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await this.UpdateOneAsync(x => x.ID == id, entity);
        }
    }
}
