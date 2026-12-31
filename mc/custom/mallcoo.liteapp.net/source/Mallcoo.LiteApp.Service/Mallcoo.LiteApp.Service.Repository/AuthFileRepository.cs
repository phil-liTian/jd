using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(AuthFileRepository))]
    public class AuthFileRepository : LiteAppBaseRepository_Mongo<AuthFile, long>
    {

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<AuthFile> AcquireAuthFile(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            var filter = Filter.Eq(nameof(AuthFile.Name), name)
              & Filter.Eq(nameof(AuthFile.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

    }
}
