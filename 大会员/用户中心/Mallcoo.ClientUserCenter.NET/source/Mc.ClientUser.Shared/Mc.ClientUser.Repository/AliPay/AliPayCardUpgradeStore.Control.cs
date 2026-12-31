using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository.AliPay
{
    public partial class AliPayCardUpgradeStore
    {
        public async Task<AliPayCardUpgradeTask> AcquireControlTaskAsync(long taskId, string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            var task = await GetTaskAsync(taskId);
            if (!await IsControlCurrentAsync(task)) return null;
            var now = DateTime.Now;
            var leased = await AcquireTaskAsync(taskId, token, now, now.AddMinutes(10));
            if (leased == null)
            {
                leased = await UpdatedTaskAsync(t => t.ID == taskId && t.TaskModelVersion == 2
                    && (t.Status == 10 || t.Status == 11 || t.Status == 12 || t.Status == 90)
                    && t.CurrentStep != 5 && (t.DispatchLease == null || t.LeaseExpiresAt <= now),
                    TaskUpdate.Set(t => t.DispatchLease, token).Set(t => t.LeaseExpiresAt, now.AddMinutes(10))
                        .Inc(t => t.LeaseVersion, 1).Set(t => t.UpdateTime, now), taskId, token);
            }
            if (leased == null) return null;
            var current = false;
            try
            {
                current = await IsControlCurrentAsync(leased);
                return current ? leased : null;
            }
            finally
            {
                if (!current) await ReleaseTaskAsync(taskId, token, DateTime.Now);
            }
        }

        private async Task<bool> IsControlCurrentAsync(AliPayCardUpgradeTask task)
        {
            if (task == null) return false;
            var config = await configs.GetAsync(c => c.MallID == task.MallID, readPreference: ReadPreference.Primary);
            return config != null && config.UpgradeTaskID == task.ID;
        }
    }
}
