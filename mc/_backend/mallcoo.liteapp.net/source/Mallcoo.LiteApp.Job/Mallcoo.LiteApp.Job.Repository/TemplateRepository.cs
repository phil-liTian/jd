using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Job.Repository
{
    /// <summary>
    /// 模板
    /// </summary>
    [DependencyIoc(typeof(TemplateRepository))]
    public class TemplateRepository : LiteAppBaseRepository_Mongo<Template, long>
    {
        /// <summary>
        /// 获取最新稳定标准版模板
        /// </summary>
        /// <returns></returns>
        public async Task<List<Template>> GetNewestTemplateList()
        {
            var filter = Filter.And(Filter.Eq(nameof(Template.IsDel), false), Filter.Regex(x => x.Version, @"^\d+(\.\d+)+$"), Filter.Eq(nameof(Template.IsStabiity), true));
            return await base.GetListAsync(filter: filter);
        }
    }
}
