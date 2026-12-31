using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 认证文件
    /// </summary>
    [DependencyIoc(typeof(AuthFileRepository))]
    public class AuthFileRepository : LiteAppBaseRepository_Mongo<AuthFile, long>
    {
        /// <summary>
        /// 查询小程序配置列表
        /// </summary>
        /// <param name="pageCount"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<AuthFile>, long>> GetPageList(int pageIndex, int PageSize)
        {
            var filter = Filter.Eq(nameof(AuthFile.IsDel), false);
            var skip = (pageIndex - 1) * PageSize;
            var limit = PageSize;
            var sort = Sort.Descending(nameof(AuthFile.ID));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<AuthFile>, long>(list, totalCount);
        }

        /// <summary>
        /// 移除认证文件
        /// </summary>
        /// <param name="AuthFileId"></param>
        /// <returns></returns>
        public async Task DeleteOne(long AuthFileId, string userName, long userId)
        {
            var filter = Filter.Eq(nameof(AuthFile.ID), AuthFileId);
            var update = Update.Set(nameof(AuthFile.IsDel), true)
                .Set(nameof(AuthFile.LastUpdateTime), DateTime.Now)
                .Set(nameof(AuthFile.Updator), userName);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 判断是否存在认证文件
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="appId"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long mallid, string appId)
        {
            var filter = Filter.And(Filter.Eq(t => t.MallID, mallid), Filter.Eq(t => t.AppID, appId),Filter.Eq(nameof(AuthFile.IsDel), false));
            return await this.ExistsAsync(filter);            
        }

        /// <summary>
        /// 添加认证文件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public async Task AddOne(AuthFile file)
        {
            await this.InsertAsync(file);
        }
    }
}
