using Mc.PayCenter.Entity.PayAccountConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 路由账号配置服务接口
    /// </summary>
    public interface IAccountRouteConfigService
    {
        /// <summary>
        /// 获取路由账号系统
        /// </summary>
        /// <param name="configId"></param>
        /// <returns></returns>
        Task<AccountRouteConfig> GetAccountRouteConfig(string configId);
    }
}
