using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.TGL;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.TGL
{
    public class TGLIceCreamMuseumConfigRepository : MLong_CustomRepostory<TGLIceCreamMuseumConfig>
    {
        [BzLogAdviceAsync(
        BzType = 37,
        ConnName = "MongoDB_SP_Mall",
        DBName = "SP_Custom",
        EntityName = "Mc.Custom.Entity.XTD.TGLIceCreamMuseumConfig")]
        public async Task<bool> UpdateConfig(long id, UpdateDefinition<TGLIceCreamMuseumConfig> update)
        {
            return (await FindOneAndUpdateAsync(e => e.ID == id, update)) != null;
        }
    }
}
