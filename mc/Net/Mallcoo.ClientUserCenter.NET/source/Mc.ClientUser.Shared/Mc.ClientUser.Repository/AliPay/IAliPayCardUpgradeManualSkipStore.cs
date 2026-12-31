using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;

namespace Mc.ClientUser.Repository.AliPay
{
    public interface IAliPayCardUpgradeManualSkipStore
    {
        Task<AliPayCardUpgradeTask> GetTaskAsync(long id);
        Task<AliPayCRMConfig> GetManualSkipConfigAsync(long mallId);
        Task<AliPayCardUpgradeDetail> GetDetailAsync(long id);
        Task<AliPayCardUpgradeTask> AcquireTaskAsync(long id, string token, DateTime now, DateTime expiresAt);
        Task ReleaseTaskAsync(long id, string token, DateTime now);
        Task<long> AllocateManualLogIdAsync();
        Task<bool> SkipFailedDetailAsync(AliPayCardUpgradeTask task, AliPayCardUpgradeDetail detail,
            AliPayCardUpgradeManualOperation operation, string token, DateTime now);
    }
}
