using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mc.Mall.Entity;

namespace Mallcoo.LiteApp.Mp.Repository
{
    /// <summary>
    /// 商场基础数据库链接
    /// 目前商场数据库较大，所以通过接口访问会影响使用
    /// </summary>
    [DependencyIoc(typeof(MallRepositoryAsync))]
    public class MallRepositoryAsync : MallBaseRepository<Mall, long>
    {
        /// <summary>
        /// 获取商场列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<Mall>> GetMalls()
        {
            var filter = Filter.Eq(nameof(Mall.Status), Status.Normal);
            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
