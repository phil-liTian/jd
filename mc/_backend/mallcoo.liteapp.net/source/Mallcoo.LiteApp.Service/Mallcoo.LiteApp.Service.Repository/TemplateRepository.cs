using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(TemplateRepository))]
    public class TemplateRepository : LiteAppBaseRepository_Mongo<Template, long>
    {
        /// <summary>
        /// 获取模板列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="version"></param>
        /// <param name="pageSize"></param>
        /// <param name="desc"></param>
        /// <param name="isStanded"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Template>, long>> GetTemplateList(int pageIndex, string version, int pageSize, string desc, bool isStanded, bool isStabiity, MiniAppType miniAppType)
        {
            var filter = Filter.Eq(nameof(Template.IsDel), false);
            if (miniAppType != MiniAppType.None)
            {
                filter = filter & Filter.Eq(nameof(Template.MiniAppType), miniAppType);
            }
            if (isStanded)
            {
                filter = filter & Filter.Regex(x => x.Version, @"^\d+(\.\d+)+$");
            }
            if (!string.IsNullOrWhiteSpace(version))
            {
                filter = filter & Filter.Where(x => x.Version.Contains(version));
            }
            if (!string.IsNullOrEmpty(desc))
            {
                filter = filter & Filter.Where(x => x.Desc.Contains(desc));
            }
            if (isStabiity)
            {
                filter = filter & Filter.Eq(nameof(Template.IsStabiity), true);
            }

            var s = Sort.Descending(x => x.ID);
            return new Tuple<List<Template>, long>(
                   await base.GetListAsync(filter: filter, sort: s, limit: pageSize, skip: (pageIndex - 1) * pageSize),
            await base.CountAsync(filter: filter));
        }
    }
}
