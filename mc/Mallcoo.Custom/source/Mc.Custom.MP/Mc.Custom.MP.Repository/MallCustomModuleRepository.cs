using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;
using Mc.Custom.Entity.YDYun;
using Mallcoo.BzLog.AOP;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 商场定制模块仓储
    /// </summary>
    public class MallCustomModuleRepository : CustomBaseRepository_Mongo<MallCustomModule, long>
    {

        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.MallCustomModule")]
        public Task<UpdateResult> UpdateOneAsync(long id, MallCustomModule entity)
        {
            return base.UpdateOneAsync(x => x.ID == id, entity);
        }
    }
}
