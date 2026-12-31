using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Park.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class ParkAuthConfigRepo : ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.ParkAuthConfig, string>
    {
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.ParkAuthConfig", IDFieldName = "_id", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.ParkAuthConfig entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
