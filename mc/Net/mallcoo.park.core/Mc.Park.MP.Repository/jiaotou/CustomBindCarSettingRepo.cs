using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class CustomBindCarSettingRepo : BaseRepository.Mongo.ParkBase_OPLog_Repository_Mongo<Mc.Park.Entity.CustomBindCarSetting, string>
    {
        [BzLogAdviceAsync(BzType = 11, ConnName = "MongoDB_SP_Mall", DBName = "SP_Park", EntityName = "Mc.Park.Entity.CustomBindCarSetting", IDFieldName = "_id", IDFieldType = IDFieldType.ObjectId)]
        public async Task UpdateAsync(string id, Mc.Park.Entity.CustomBindCarSetting entity, MongoDB.Bson.BsonDocument entityold, bool isUpset = false)
        {
            await this.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
