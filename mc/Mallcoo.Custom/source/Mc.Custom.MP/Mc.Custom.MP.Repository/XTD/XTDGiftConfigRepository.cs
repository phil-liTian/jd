using Mc.Custom.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.XTD;
using Mallcoo.BzLog.AOP;
using MongoDB.Driver;

namespace Mc.Custom.MP.Repository.XTD
{
    public class XTDGiftConfigRepository : MLong_CustomRepostory<XTDGiftConfig>
    {
        [BzLogAdviceAsync(
          BzType = 37,
          ConnName = "MongoDB_SP_Mall",
          DBName = "SP_Custom",
          EntityName = "Mc.Custom.Entity.XTD.XTDGiftConfig")]
        public async Task<bool> UpdateConfig(long id, UpdateDefinition<XTDGiftConfig> update)
        {
           return (await FindOneAndUpdateAsync(e => e.ID == id, update))!=null;
        }
    }
}
