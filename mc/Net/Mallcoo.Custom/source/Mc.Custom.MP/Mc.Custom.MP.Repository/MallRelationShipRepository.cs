using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class MallRelationShipRepository : MLong_CustomRepostory<MallRelationShip>
    {
        /// <summary>
        /// 更新券包规则
        /// </summary>
        /// <param name="id"></param>
        /// <param name="package"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.MallRelationShip")]
        public async Task<bool> UpdateMallRelationShipAsync(long id, MallRelationShip update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }

        /// <summary>
        /// 删除配置信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task RmoveConfig(long id, UpdateDefinition<MallRelationShip> update)
        {
            var filter = Filter.Where(x => x.ID == id);
            await base.FindOneAndUpdateAsync(filter, update);
        }
    }
}
