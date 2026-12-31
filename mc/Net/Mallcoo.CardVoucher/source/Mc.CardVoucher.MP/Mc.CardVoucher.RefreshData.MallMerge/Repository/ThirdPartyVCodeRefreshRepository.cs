using Mc.CardVoucher.Entity;

namespace Mc.CardVoucher.RefreshData.MallMerge.Repository
{
    /// <summary>
    /// ThirdPartyVCode：只改 MallID，不改主键（主键为 MallID+VCode，迁商场时保持不变）。
    /// </summary>
    public class ThirdPartyVCodeRefreshRepository
        : MallIdOnlyRefreshRepository<ThirdPartyVCode, string, ThirdPartyVCodeRefreshItem>
    {
        public ThirdPartyVCodeRefreshRepository(string connectionString, string dbName)
            : base(connectionString, dbName, KeyKind.PlainString, RefreshMode.MallIdIndex)
        {
        }
    }
}
