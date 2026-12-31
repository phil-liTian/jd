using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.XTD
{
    public class XTDGreenPolymerizationRepository : MLong_CustomRepostory<XTDGreenPolymerization>
    {
        [BzLogAdviceAsync(
          BzType = 37,
          ConnName = "MongoDB_SP_Mall",
          DBName = "SP_Custom",
          EntityName = "Mc.Custom.Entity.XTD.XTDGreenPolymerization")]
        public async Task<bool> UpdateXTDGreenPolymerization(long id, UpdateDefinition<XTDGreenPolymerization> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update)) != null;
        }

        public async Task<XTDGreenPolymerization> GetXTDGreenPolymerization(long id,long mallid) {
            return await GetAsync(x => x.ID == id && x.MallID == mallid);
        }
    }
}
