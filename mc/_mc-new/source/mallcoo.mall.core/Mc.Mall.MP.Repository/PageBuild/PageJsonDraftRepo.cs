using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 页面列表
    /// </summary>
    public class PageJsonDraftRepo : BaseETRepo<PageJsonDraft, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageId"></param>
        /// <param name="pageType"></param>
        /// <param name="platForm"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<PageJsonDraft> GetV2(long mallID, long pageId, PageType pageType, PlatForm platForm, string appId)
        {
            List<FilterDefinition<PageJsonDraft>> filterList = new List<FilterDefinition<PageJsonDraft>>();
            ///// 草稿中不管平台直接通过PageID对应
            //filterList.Add(Filter.Eq(x => x.PageType, pageType));
            //filterList.Add(Filter.Eq(x => x.PlatForm, platForm));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.PageID, pageId));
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

        /// <summary>
        /// 设置PageJson状态
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pageId"></param>
        /// <param name="userName"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<bool> ModifyPageJsonStatus(long mallID, long pageId, string userName, long userID)
        {
            var filter = Filter.And(Filter.Eq(nameof(PageJsonDraft.MallID), mallID),
                                   Filter.Eq(nameof(PageJsonDraft.PageID), pageId));
            var update = Update.Set(nameof(PageJsonDraft.Status), Status.Deleted)
                               .Set(nameof(PageJsonDraft.UpdateTime), DateTime.Now)
                               .Set(nameof(PageJsonDraft.Updator), userName)
                               .Set(nameof(PageJsonDraft.UpdatorID), userID);
            var updateEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return updateEn != null;
        }

        /// <summary>
        /// 获取草稿Json数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIdList"></param>
        /// <returns></returns>
        public async Task<List<PageJsonDraft>> GetPageJsonDraftList(long mallId, List<long> pageIdList)
        {
            var filter = Filter.And(Filter.Eq(nameof(PageJsonDraft.MallID), mallId), Filter.In(nameof(PageJsonDraft.PageID), pageIdList));
            var projection = Projection.Include(x => x.MallID).Include(x => x.PageID);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

    }
}
