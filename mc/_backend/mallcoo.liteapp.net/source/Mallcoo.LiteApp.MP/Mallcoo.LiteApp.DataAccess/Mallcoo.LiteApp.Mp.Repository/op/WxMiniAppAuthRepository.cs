using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity.WxMini;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(WxMiniAppAuthRepository))]
    public class WxMiniAppAuthRepository : OPServiceRepository_Mongo<WxMiniAppAuth, long>
    {
        /// <summary>
        /// 获取开放平台小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<WxMiniAppAuth>, long>> GetOpLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(WxMiniAppAuth.Status), Status.Normal);
            if (mallId > 0)
            {
                filter = filter & Filter.Where(l => l.MallIDs.Contains(mallId));
            }
            var sort = Sort.Descending(nameof(WxMiniAppAuth.ID));
            var list = await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var totalCount = await this.CountAsync(filter);
            return new Tuple<List<WxMiniAppAuth>, long>(list, totalCount);
        }
    }
}
