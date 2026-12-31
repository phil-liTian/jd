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
    public class XTDShopSyncRecordRepository : MLong_CustomRepostory<XTDShopSyncRecord>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
           BzType = 37,
           ConnName = "MongoDB_SP_Mall",
           DBName = "SP_Custom",
           EntityName = "Mc.Custom.Entity.XTD.XTDShopSyncRecord")]
        public async Task UpdateRecord(long id, UpdateDefinition<XTDShopSyncRecord> update)
        {
            await base.FindOneAndUpdateAsync(x => x.ID == id, update);
        }
    }
}
