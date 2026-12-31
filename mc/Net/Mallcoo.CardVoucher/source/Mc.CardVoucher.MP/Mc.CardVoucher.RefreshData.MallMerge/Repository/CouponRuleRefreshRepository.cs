using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.CardVoucher.Entity;
using MongoDB.Driver;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// CouponRule：与 CardVoucherRule 主键一致（CouponRule.ID == CardVoucherRule.ID），
    /// 不做独立分页，随 CardVoucherRule 批次按 _id 集合更新 MallID ∈ 源集合的记录。
    /// </summary>
    public class CouponRuleRefreshRepository
        : MallIdOnlyRefreshRepository<CouponRule, long, MallIdLongRefreshItem>
    {
        public CouponRuleRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.Int64)
        {
        }

        public Task<ApplyResult> UpdateMallIdByIdsAsync(List<long> ids, IReadOnlyList<long> sourceMallIds, long targetMallId)
            => UpdateManyByIdsAsync(ids,
                Builders<CouponRule>.Update.Set("MallID", targetMallId),
                Builders<CouponRule>.Filter.In("MallID", sourceMallIds));
    }
}
