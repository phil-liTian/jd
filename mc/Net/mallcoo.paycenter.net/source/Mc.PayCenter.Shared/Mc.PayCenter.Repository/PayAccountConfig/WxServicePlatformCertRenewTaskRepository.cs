using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    /// <summary>
    /// 微信服务商平台账号更新任务仓储
    /// </summary>
    [DependencyIoc(typeof(WxServicePlatformCertRenewTaskRepository))]
    public class WxServicePlatformCertRenewTaskRepository : BaseRepositoryAsync<WxServicePlatformCertRenewTask, long>
    {

    }
}
