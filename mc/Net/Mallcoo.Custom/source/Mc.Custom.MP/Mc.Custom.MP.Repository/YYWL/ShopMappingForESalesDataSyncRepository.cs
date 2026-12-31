using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Upgrade;
using Mc.Custom.Entity.YYWL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.YYWL
{
    public class ShopMappingForESalesDataSyncRepository : CustomBaseRepository_Mongo<ShopMappingForESalesDataSync, long>
    {
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.YYWL.ShopMappingForESalesDataSync")]
        public async Task UpdateShopMappingAsync(long id, ShopMappingForESalesDataSync data)
        {
            await UpdateOneAsync(e => e.ID == id, data);
        }
    }
}
