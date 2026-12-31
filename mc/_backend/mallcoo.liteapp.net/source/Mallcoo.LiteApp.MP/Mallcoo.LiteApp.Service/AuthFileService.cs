using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Service
{
    public class AuthFileService
    {
        private AuthFileRepository authFileRepo = GlobalAppContext.ServiceProvider.GetRequiredService<AuthFileRepository>();

        /// <summary>
        /// 获取认证文件
        /// </summary>
        /// <param name="iD"></param>
        /// <returns></returns>
        public Task<AuthFile> GetAuthFile(long iD)
        {
            return authFileRepo.GetAsync(iD);
        }

        /// <summary>
        /// 新增或者更新验证文件
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="appID"></param>
        /// <param name="authContent"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<AuthFile> AddOrUpdateAuthFile(long id, string name, string appID, string authContent, long mallID, string userName, long userId)
        {
            if (id == 0)
            {
                var authFile = new AuthFile()
                {
                    Name = name,
                    AppID = appID,
                    AuthContent = authContent,
                    MallID = mallID,
                    CreateTime = DateTime.Now,
                    Creator = userName,
                    IsDel = false,
                    LastUpdateTime = DateTime.Now,
                    Updator = userName
                };

                await authFileRepo.InsertAsync(authFile);
                return authFile;
            }

            return await authFileRepo.FindOneAndUpdateAsync(x => x.ID == id, s => s.Set(x => x.Name, name)
                 .Set(x => x.AppID, appID)
                 .Set(x => x.AuthContent, authContent)
                 .Set(x => x.MallID, mallID)
                 .Set(x => x.Updator, userName)
                 .Set(x => x.LastUpdateTime, DateTime.Now)
                 .Set(x => x.LastUpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 获取验证文件列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWord"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<AuthFile>, long>> GetAuthFileList(long mallID, string keyWord, int pageIndex, int pageSize)
        {
            return await authFileRepo.GetPageList(pageIndex, pageSize);
        }


        /// <summary>
        /// 移除认证文件
        /// </summary>
        /// <param name="authFileId"></param>
        /// <returns></returns>
        public async Task DeleteOne(long authFileId, string userName, long userId)
        {
            await authFileRepo.DeleteOne(authFileId, userName, userId);
        }
    }
}
