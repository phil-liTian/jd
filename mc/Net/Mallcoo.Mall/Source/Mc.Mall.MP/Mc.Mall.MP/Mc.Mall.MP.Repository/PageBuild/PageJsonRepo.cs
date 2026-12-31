using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.PageBuild
{
    public class PageJsonRepo : BaseETRepo<PageJson, long>
    {

        public async Task<PageJson> Get(long mallID, PageType pageType, PlatForm platForm,string appId) {
            List<FilterDefinition<PageJson>> filterList = new List<FilterDefinition<PageJson>>();
            filterList.Add(Filter.Eq(x => x.PageType, pageType));
            filterList.Add(Filter.Eq(x => x.PlatForm, platForm));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));
            if (string.IsNullOrEmpty(appId))
            {
                filterList.Add(Filter.Where(x => string.IsNullOrEmpty(x.AppId)));
            }
            else {
                filterList.Add(Filter.Eq(x => x.AppId, appId));
            }
            var filter = Filter.And(filterList);
            return await GetAsync(filter);
        }

    }
}
