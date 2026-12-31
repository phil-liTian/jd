using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class XDCXRightConfigRepo : ParkBase_OPLog_Repository_Mongo<XDCXRightConfig, string>
    {
        public async Task UpdateAsync(string id, XDCXRightConfig entity, BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
