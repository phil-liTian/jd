using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    /// <summary>
    /// 微信支付平台证书更新任务
    /// </summary>
    [DependencyIoc(typeof(WxPayPlatformCertUpdateTaskRepository))]
    public class WxPayPlatformCertUpdateTaskRepository : BaseRepositoryAsync<WxPayPlatformCertUpdateTask, long>
    {

    }
}
