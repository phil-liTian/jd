using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    /// <summary>
    /// 组件相关service
    /// </summary>
    public class ComponentService
    {
        private BusinessMiniAppRepository businessMiniAppRepository = GlobalAppContext.ServiceProvider.GetRequiredService<BusinessMiniAppRepository>();

        /// <summary>
        /// 获取业务相关小程序数据的服务
        /// </summary>
        public async Task<BusinessMiniApp> GetBusinessMiniAppData(long mallId, CommonCodeBussiness commonCodeBussiness)
        {
            var config = await businessMiniAppRepository.GetBusinessMiniApp(mallId, commonCodeBussiness);
            return config;
        }

        /// <summary>
        /// 保存commonCode的小程序设置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task SaveBusinessMiniAppData(BusinessMiniApp businessMiniApp)
        {
            await businessMiniAppRepository.SetBusinessDefaultApp(businessMiniApp);
        }


        #region 刷数据

        /// <summary>
        /// 更新通用BusinessMiniApp数据
        /// </summary>
        /// <returns></returns>
        public async Task UpdateBusinessMiniApp()
        {
            await businessMiniAppRepository.UpdateBusinessMiniApps();
        }

        #endregion


    }
}
