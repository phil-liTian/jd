using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity;

namespace Mallcoo.LiteApp.DataAccess.op
{
    [DependencyIoc(typeof(AppAuthRepository))]
    public class AppAuthRepository : OPServiceRepository_Mongo<AppAuth, long>
    {
        /// <summary>
        /// 获取开放平台小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<List<AppAuth>, long>> GetAliLiteAppList(long mallId, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(nameof(AppAuth.Status), Status.Normal) &
                Filter.Where(l => l.AppTypes.Contains(3));//3是支付宝小程序
            if (mallId > 0)
            {
                filter = filter & Filter.Where(l => l.MallInfos != null && l.MallInfos.Any(m => m.MallID == mallId));
            }
            var sort = Sort.Descending(nameof(AppAuth.ID));
            var list = await this.GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var totalCount = await this.CountAsync(filter);
            return new Tuple<List<AppAuth>, long>(list, totalCount);
        }
    }
}
