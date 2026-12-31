using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(AuthFileService))]
    public class AuthFileService
    {
        /// <summary>
        /// 
        /// </summary>
        private AuthFileRepository authFileRep = null;
        public AuthFileService()
        {
            authFileRep= GlobalAppContext.ServiceProvider.GetRequiredService<AuthFileRepository>();
        }

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<AuthFile> AcquireAuthFile(string name)
        {
            var result = await authFileRep.AcquireAuthFile(name);
            return result;
        }
    }
}
