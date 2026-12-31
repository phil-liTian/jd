using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;

namespace Mc.ClientUser.Repository.AliPay
{
    public interface IAliPayProjectTemplateEditStore
    {
        Task<AliPayCRMConfig> GetConfigAsync(long mallId);
        Task<AliPayCardUpgradeTask> GetTaskAsync(long taskId);
        Task<List<MemberCardConfigSNS>> GetTemplatesAsync(long mallId);
        Task<AliPayCardUpgradeTask> AcquireControlAsync(long taskId, string token);
        Task ReleaseControlAsync(long taskId, string token);
        Task<bool> SaveAsync(AliPayCRMConfig config, AliPayCardUpgradeTask task,
            MemberCardConfigSNS template, string templateId, string token, long operatorId, string operatorName);
    }
}
