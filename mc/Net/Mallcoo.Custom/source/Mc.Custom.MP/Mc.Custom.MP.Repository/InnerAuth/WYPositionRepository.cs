using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.InnerAuth;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.InnerAuth
{
    /// <summary>
    /// 吾悦岗位
    /// </summary>
    public class WYPositionRepository : CustomBaseRepository_Mongo<WYPosition, long>
    {
        /// <summary>
        /// 更新岗位
        /// </summary>
        /// <returns></returns>
        [BzLogAdviceAsync(
        BzType = 37,
        ConnName = "MongoDB_SP_Mall",
        DBName = "SP_Custom",
        EntityName = "Mc.Custom.Entity.InnerAuth.WYPosition")]
        public async Task UpdatePosition(long id, UpdateDefinition<WYPosition> update) {
            await base.FindOneAndUpdateAsync(x => x.ID == id, update);
        }

    }
    /// <summary>
    /// 吾悦雇员
    /// </summary>
    public class WYEmployeeRepository : CustomBaseRepository_Mongo<WYEmployee, long>
    { 
    
    }
}
