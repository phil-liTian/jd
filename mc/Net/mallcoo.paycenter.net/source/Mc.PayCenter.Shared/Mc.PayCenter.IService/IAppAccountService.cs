using System.Threading.Tasks;
using Mc.PayCenter.Entity.App;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 应用账号服务接口
    /// </summary>
    public interface IAppAccountService
    {
        /// <summary>
        /// 根据ID获取应用系统配置信息
        /// </summary>
        /// <param name="id">应用ID</param>
        /// <returns></returns>
        Task<AppAccount> GetAccount(int id);
        /// <summary>
        /// 根据ID获取应用的支付单号抬头
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<string> GetIdPre(int id);
    }
}
