using Mc.CardVoucher.Entity;
using MongoDB.Driver;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>PutInCouponManage：改 MallID + MallName。</summary>
    public class PutInCouponManageRefreshRepository
        : MallIdOnlyRefreshRepository<PutInCouponManage, long, MallIdLongRefreshItem>
    {
        public PutInCouponManageRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.Int64, RefreshMode.MallIdIndex)
        {
        }

        protected override UpdateDefinition<PutInCouponManage> BuildUpdate(long targetMallId, string targetMallName, string targetMallLogo)
        {
            var update = Builders<PutInCouponManage>.Update.Set("MallID", targetMallId);
            if (!string.IsNullOrEmpty(targetMallName))
                update = update.Set("MallName", targetMallName);
            return update;
        }
    }

    /// <summary>CouponAffiliateV2：改 MallID + MallLogo。</summary>
    public class CouponAffiliateV2RefreshRepository
        : MallIdOnlyRefreshRepository<CouponAffiliateV2, long, MallIdLongRefreshItem>
    {
        public CouponAffiliateV2RefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.Int64)
        {
        }

        protected override UpdateDefinition<CouponAffiliateV2> BuildUpdate(long targetMallId, string targetMallName, string targetMallLogo)
        {
            var update = Builders<CouponAffiliateV2>.Update.Set("MallID", targetMallId);
            if (!string.IsNullOrEmpty(targetMallLogo))
                update = update.Set("MallLogo", targetMallLogo);
            return update;
        }
    }
}
