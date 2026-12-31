using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 模板
    /// </summary>
    [DependencyIoc(typeof(TemplateRepository))]
    public class TemplateRepository : LiteAppBaseRepository_Mongo<Template, long>
    {
        /// <summary>
        /// 添加模板数据
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task AddOne(Template template)
        {
            await this.InsertAsync(template);
        }

        /// <summary>
        /// 修改数据,修改模板只修改版本号和描述
        /// 注意这边修改版本号，并不会是修改小程序中的版本号
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task UpdateOne(Template template)
        {
            var filter = Filter.Eq(nameof(Template.ID), template.ID);
            var update = Update.Set(nameof(Template.Desc), template.Desc)
                .Set(nameof(Template.Introduce), template.Introduce)
                .Set(nameof(Template.LastUpdateTime), DateTime.Now)
                .Set(nameof(Template.VersionType), template.VersionType)
                .Set(nameof(Template.IsTrial), template.IsTrial);
            await this.UpdateOneAsync(filter, update);
        }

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
                //filter = filter & Filter.Regex(x => x.Version, @"^\d+(\.\d+)+$");
                filter = filter & Filter.Eq(nameof(Template.VersionType), VersionType.Standard);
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

        public async Task UpdateTemplateType()
        {
            var collections = await this.GetListAsync();
            foreach (var item in collections)
            {
                if (item.MiniAppType == MiniAppType.None)
                {
                    var update = Update.Set(nameof(Template.MiniAppType), MiniAppType.WxMini);
                    var filter = Filter.Eq(nameof(Template.ID), item.ID);
                    await this.UpdateOneAsync(filter, update);
                }
            }
        }

        /// <summary>
        /// 修改小程序模板稳定性
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <param name="isCanJump"></param>
        /// <returns></returns>
        public async Task UpdateStabiityAttribute(long templateId, bool isStabiity)
        {
            var filter = Filter.Eq(nameof(Template.ID), templateId);
            var update = Update.Set(nameof(Template.IsStabiity), isStabiity)
                .Set(nameof(Template.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取最新稳定标准版模板
        /// </summary>
        /// <returns></returns>
        public async Task<List<Template>> GetNewestTemplateList()
        {
            var filter = Filter.And(Filter.Eq(nameof(Template.IsDel), false), Filter.Regex(x => x.Version, @"^\d+(\.\d+)+$"), Filter.Eq(nameof(Template.IsStabiity), true));
            return await base.GetListAsync(filter: filter);
        }
        /// <summary>
        /// 根据模板获取模板内容
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Template> GetTemplate(long id) {
            var filter = Filter.Eq(nameof(Template.ID), id);
            return await base.GetAsync(filter: filter);
        }
    }
}
