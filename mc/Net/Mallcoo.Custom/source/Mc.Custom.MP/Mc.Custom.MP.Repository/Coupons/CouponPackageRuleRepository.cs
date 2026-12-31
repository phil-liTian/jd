using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Package;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Coupons
{
    public class CouponPackageRuleRepository : CustomBaseRepository_Mongo<CouponPackageRule, long>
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
            EntityName = "Mc.Custom.Entity.Coupons.Package.CouponPackageRule")]
        public async Task<bool> UpdateCouponPackageRuleAsync(long id, CouponPackageRule update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id,update)!=null;
        }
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
            EntityName = "Mc.Custom.Entity.Coupons.Package.CouponPackageRule")]
        public async Task<bool> UpdateCouponPackageRuleAsync(long id, UpdateDefinition<CouponPackageRule> update)
        {
            return await base.FindOneAndUpdateAsync(o => o.ID == id, update) != null;
        }
    }
}
