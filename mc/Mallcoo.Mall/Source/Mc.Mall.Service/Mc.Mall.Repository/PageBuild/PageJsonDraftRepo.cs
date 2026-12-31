using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.PageBuild
{
    public class PageJsonDraftRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.PageBuild.PageJsonDraft, long>
    {
        /// <summary>
        /// 查询草稿箱数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageId"></param>
        /// <returns></returns>
        public async Task<Entity.PageBuild.PageJsonDraft> Get(long mallID, long pageId)
        {
            List<FilterDefinition<Entity.PageBuild.PageJsonDraft>> filterList = new List<FilterDefinition<Entity.PageBuild.PageJsonDraft>>();
            filterList.Add(Filter.Eq(x => x.PageID, pageId));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Enum.Status.Normal));

            var filter = Filter.And(filterList);
            return await GetAsync(filter);
        }
    }
}
