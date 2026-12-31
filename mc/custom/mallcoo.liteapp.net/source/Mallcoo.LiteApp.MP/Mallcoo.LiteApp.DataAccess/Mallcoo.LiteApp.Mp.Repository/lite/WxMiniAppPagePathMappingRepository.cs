using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(WxMiniAppPagePathMappingRepository))]
    public class WxMiniAppPagePathMappingRepository : LiteAppBaseRepository_Mongo<WxMiniAppPagePathMapping, long>
    {
        /// <summary>
        /// 列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<WxMiniAppPagePathMapping>> GetWxMiniAppPagePathMappings(string businessName, int pageSize, int pageIndex)
        {
            var result = new Pager<WxMiniAppPagePathMapping>()
            {
                Data = new List<WxMiniAppPagePathMapping>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(WxMiniAppPagePathMapping.IsDel), false);

            if (!string.IsNullOrEmpty(businessName))
            {
                filter = filter & Filter.Regex(nameof(WxMiniAppPagePathMapping.BusinessName), businessName);
            }
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniAppPagePathMapping.CreateTime));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        public async Task UpdateOne(WxMiniAppPagePathMapping mapping)
        {
            var filter = Filter.Eq(nameof(WxMiniAppPagePathMapping.ID), mapping.ID);
            var update = Update.Set(nameof(WxMiniAppPagePathMapping.PagePath), mapping.PagePath)
                .Set(nameof(WxMiniAppPagePathMapping.BusinessName), mapping.BusinessName);
            await this.UpdateOneAsync(filter, update);
        }

        public async Task<WxMiniAppPagePathMapping> GetWxMiniAppPagePathMapping(long mappingId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppPagePathMapping.ID), mappingId)
                & Filter.Eq(nameof(WxMiniAppPagePathMapping.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

        public async Task DeleteMiniAppPagePathMapping(long mappingId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppPagePathMapping.ID), mappingId);
            var update = Update.Set(nameof(WxMiniAppPagePathMapping.IsDel), true)
                 .Set(nameof(WxMiniAppPagePathMapping.LastUpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
