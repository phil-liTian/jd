using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class YDBonusCofingRepo : ParkBase_OPLog_Repository_Mongo<YDBounsConfig, string>
    {
        public async Task UpdateAsync(string id, YDBounsConfig entity, BsonDocument entityold, bool isUpset = false)
        {
            await base.UpdateAsync(x => x.ID == id, entity, entityold);
        }
    }
}
