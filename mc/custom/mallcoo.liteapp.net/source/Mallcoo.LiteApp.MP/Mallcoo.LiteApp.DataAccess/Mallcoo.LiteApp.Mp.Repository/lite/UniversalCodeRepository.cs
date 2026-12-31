using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.ShortCode;
using Mallcoo.LiteApp.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Mp.Repository.lite
{
    [DependencyIoc(typeof(UniversalCodeRepository))]
    public class UniversalCodeRepository : LiteAppBaseRepository_Mongo<UniversalCode, long>
    {
        /// <summary>
        /// 小程序列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<UniversalCode>> GetUniversalCodes(long? mallId, int pageSize, int pageIndex)
        {
            Pager<UniversalCode> result = new Pager<UniversalCode>()
            {
                Data = new List<UniversalCode>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(UniversalCode.IsDel), false);
            if (mallId.HasValue && mallId > 0)
            {
                filter = filter & Filter.Eq(nameof(UniversalCode.MallID), mallId);
            }


            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(UniversalCode.ID));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }

        /// <summary>
        /// 获取小程序信息
        /// </summary>
        /// <returns></returns>
        public async Task<UniversalCode> GetUniversalCode(long id)
        {
            var filter = Filter.Eq(nameof(UniversalCode.ID), id)
                & Filter.Eq(nameof(UniversalCode.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }
        /// <summary>
        /// 更新当前小程序
        /// </summary>
        /// <returns></returns>
        public async Task DeteleOne(UniversalCode universalCode)
        {
            var filter = Filter.Eq(nameof(UniversalCode.ID), universalCode.ID);
            var update = Update.Set(nameof(UniversalCode.IsDel), true);
            await this.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 更新支付宝的RouteGroup
        /// </summary>
        /// <param name="id"></param>
        /// <param name="aliRouteGroup"></param>
        /// <returns></returns>
        public async Task updateAliRouteGroup(long id, string aliRouteGroup)
        {
            var filter = Filter.Eq(nameof(UniversalCode.ID), id);
            var update = Update.Set(nameof(UniversalCode.AliRouteGroup), aliRouteGroup);
            await this.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 判断相同的规则配置是否存在
        /// </summary>
        /// <param name="wxAppId"></param>
        /// <param name="aliAppId"></param>
        /// <returns></returns>
        public async Task<bool> exists(string wxAppId, string aliAppId)
        {
            var filter = Filter.Eq(nameof(UniversalCode.WxMiniAppId), wxAppId) & Filter.Eq(nameof(UniversalCode.AliMiniAppId), aliAppId) & Filter.Eq(nameof(UniversalCode.IsDel), false);
            return await this.ExistsAsync(filter);
        }

    }
}
