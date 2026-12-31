using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.PageBuild
{
    public class PageJsonRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.PageBuild.PageJson, long>
    {
        public async Task<Entity.PageBuild.PageJson> Get(long mallID, PageType pageType, PlatForm platForm, string appId)
        {
            List<FilterDefinition<Entity.PageBuild.PageJson>> filterList = new List<FilterDefinition<Entity.PageBuild.PageJson>>();
            filterList.Add(Filter.Eq(x => x.PageType, pageType));
            filterList.Add(Filter.Eq(x => x.PlatForm, platForm));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            if (string.IsNullOrEmpty(appId))
            {
                filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.AppId)));
            }
            else
            {
                filterList.Add(Filter.Eq(x => x.AppId, appId));
            }
            var filter = Filter.And(filterList);
            return await GetAsync(filter);
        }

        #region 根据条件查询json信息
        /// <summary>
        /// 根据条件查询json信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageType">页面类型</param>
        /// <param name="platForm">页面平台</param>
        /// <param name="appId">小程序AppID</param>
        /// <returns></returns>
        public async Task<Entity.PageBuild.PageJson> GetEntityBy(long mallID, PageType pageType, PlatForm platForm, string appId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID,mallID),
                                Filter.Eq(x => x.PageType,pageType),
                                Filter.Eq(x => x.PlatForm,platForm),
                                Filter.Eq(x => x.AppId,appId)
                );
            var projection = Projection.Include(x => x.ID).Include(x => x.PageID);
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

    }
}
