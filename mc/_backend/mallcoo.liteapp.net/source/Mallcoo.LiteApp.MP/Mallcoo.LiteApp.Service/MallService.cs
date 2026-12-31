using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Mp.Repository;
using Mc.Mall.Entity;
using Microsoft.Extensions.DependencyInjection;
namespace Mallcoo.LiteApp.Service
{
    public class MallService
    {
        private MallRepositoryAsync mallRepo = GlobalAppContext.ServiceProvider.GetRequiredService<MallRepositoryAsync>();

        /// <summary>
        /// 获取所有状态为正常的商场
        /// </summary>
        /// <returns></returns>
        public async Task<List<Mall>> GetMalls()
        {
            return await mallRepo.GetMalls();
        }

    }
}
