using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class MarketingProductRelatedCouponRepository : CustomBaseRepository_Mongo<MarketingProductRelatedCoupon, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        public MarketingProductRelatedCouponRepository() : base()
        {

        }
        #endregion

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="relatedCoupon"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.XC.MarketingProductRelatedCoupon")]
        public async Task<bool> UpdateOneAsync(MarketingProductRelatedCoupon relatedCoupon)
        {
            return await base.UpdateOneAsync(o => o.ID == relatedCoupon.ID, relatedCoupon) != null;
        }
    }
}
