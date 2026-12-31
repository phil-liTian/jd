using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mc.YunShanFu.Service.Entity;

namespace Mallcoo.LiteApp.DataAccess.op
{
    [DependencyIoc(typeof(YunShanFuAppConfigRepository))]
    public class YunShanFuAppConfigRepository : OPServiceRepository_Mongo<YunShanFuAppConfig, long>
    {
        /// <summary>
        /// 获取开放平台小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<YunShanFuAppConfig>, long>> GetYunshanfuLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(YunShanFuAppConfig.Status), Status.Normal);
            if (mallId > 0)
            {
                filter = filter & Filter.Where(l => l.MallID == mallId);
            }
            var sort = Sort.Descending(nameof(YunShanFuAppConfig.ID));
            var list = await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var totalCount = await this.CountAsync(filter);
            return new Tuple<List<YunShanFuAppConfig>, long>(list, totalCount);
        }
    }
}
