using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 配置文件
    /// </summary>
    [DependencyIoc(typeof(ConfigRepository))]
    public class ConfigRepository : LiteAppBaseRepository_Mongo<Config, long>
    {
        public async Task<Tuple<List<Config>, long>> GetPageList(string desc, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(Config.State), Enum.State.Enable);
            if (!string.IsNullOrEmpty(desc))
            {
                filter = filter & Filter.Regex(nameof(Config.Desc), desc);
            }
            var skip = (pageIndex - 1) * pageSize;
            var limit = pageSize;
            var sort = Sort.Descending(nameof(Config.ID));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<Config>, long>(list, totalCount);
        }
    }
}
