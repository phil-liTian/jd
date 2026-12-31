using Mallcoo.BzLog.AOP;
using Mallcoo.BzLog.Enum;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class GiftPackageRepo: MallBase_OPLog_Repository_Mongo<GiftPackage,long>
    {
        /// <summary>
        /// 修改礼包配置
        /// </summary>
        /// <param name="giftPackageID"></param>
        /// <param name="giftPackage"></param>
        /// <param name="UpdatorID"></param>
        /// <param name="Updator"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 44, ConnName = "MongoDB_SP_Mall", DBName = "SP_Mall", EntityName = "Mc.Mall.Entity.GiftPackage", IDFieldType = IDFieldType.Long)]
        public async Task UpdateGiftPackage(long giftPackageID, GiftPackage giftPackage, long UpdatorID, string Updator)
        {
            var update = Update.Set(x => x.PID, giftPackage.PID)
                               .Set(x => x.IsOpenPackage, giftPackage.IsOpenPackage)
                               .Set(x => x.StartDate, giftPackage.StartDate)
                               .Set(x => x.EndDate, giftPackage.EndDate)
                               .Set(x => x.GetCondition, giftPackage.GetCondition)
                               //.Set(x => x.GiftPackageType, giftPackage.GiftPackageType)
                               .Set(x => x.UpdatorID, UpdatorID)
                               .Set(x => x.Updator, Updator)
                               .Set(x => x.UpdateTime, giftPackage.UpdateTime)
                               .Set(x => x.GetDays, giftPackage.GetDays);

            //更新giftPackage字段
            await UpdateOneAsync(t => t.ID == giftPackageID, update);

        }
    }
}
