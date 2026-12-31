using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class ShopConfigRepo : MallBase_OPLog_Repository_Mongo<Mc.Mall.Entity.ShopConfig, long>
    {
        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="shopconfigID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopConfig"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 2, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.ShopConfig")]
        public async Task UpdateShopConfig(long shopconfigID,long shopID, ShopConfig shopConfig)
        {
            var update = Update.Set(x => x.PasswordForVerify, shopConfig.PasswordForVerify)
                               .Set(x => x.IsComment, shopConfig.IsComment)
                               .Set(x => x.MallID, shopConfig.MallID)
                               .Set(x => x.UpdatorID, shopConfig.UpdatorID)
                               .Set(x => x.Updator, shopConfig.Updator)
                               .Set(x => x.UpdateTime, shopConfig.UpdateTime);

            await UpdateOneAsync(t => t.ShopID == shopID, update);

        }

        [BzLogAdviceAsync(BzType = 2, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.ShopConfig")]
        public async Task UpdateShopShareConfig(long shopconfigID, Entity.Common.WeixinRelay weixinrelay,long updatorID,string updator)
        {
            var update = Update.Set(x => x.WeixinRelay, weixinrelay)
                               .Set(x => x.UpdatorID, updatorID)
                               .Set(x => x.Updator, updator)
                               .Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(t => t.ID == shopconfigID, update);

        }
    }
}
