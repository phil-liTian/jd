using Mallcoo.BzLog.AOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class MallRightsRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.MallRights, long>
    {
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.MallRights")]
        public async Task UpdateAsync(long id, Mc.Park.Entity.MallRights entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await this.UpdateOneAsync(x => x.ID == id, entity);
        }
    }
}
