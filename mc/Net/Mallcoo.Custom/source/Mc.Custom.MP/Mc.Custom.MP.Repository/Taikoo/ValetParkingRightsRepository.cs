using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Taikoo;
using Mc.Custom.Entity.Upgrade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class ValetParkingRightsRepository : CustomBaseRepository_Mongo<ValetParkingRights, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public ValetParkingRightsRepository() : base()
        {

        }
        #endregion

        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.Taikoo.ValetParkingRights")]
        public async Task UpdateRightsAsync(long id, ValetParkingRights right)
        {
            await UpdateOneAsync(e=>e.ID == id, right);
        }
    }
}
