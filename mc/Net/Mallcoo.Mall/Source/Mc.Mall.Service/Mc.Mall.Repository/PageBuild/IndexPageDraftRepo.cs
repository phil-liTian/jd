using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.PageBuild
{
    /// <summary>
    /// 首页草稿
    /// </summary>
    public class IndexPageDraftRepo : MallSPBaseRepository_Mongo<IndexPageDraft, long>
    {

        #region 根据pageID查询包含的首页导航,如果有则返回首页导航的ID
        /// <summary>
        /// 根据pageID查询包含的首页导航,如果有则返回首页导航的ID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">页面ID</param>
        /// <returns></returns>
        public async Task<long> GetNavigatorID(long mallID, long pageID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, pageID),
                                Filter.Eq(x => x.MallID, mallID)
                );
            var projection = Projection.Include(x => x.PageItemList);
            var pageDraftEn = await base.GetAsync(filter: filter, projection: projection);
            if(pageDraftEn!=null && pageDraftEn.PageItemList!=null && pageDraftEn.PageItemList.Count>0)
            {
                var navigatorEn = pageDraftEn.PageItemList.Find(x => x.PageAsse == Enum.PageAsse.Navigator);
                if (navigatorEn != null)
                    return navigatorEn.PageAsseID;
            }
            return 0;
            
        }
        #endregion

        #region 根据ID查询数据
        /// <summary>
        /// 根据ID查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">草稿页面ID</param>
        /// <returns></returns>
        public async Task<PageGlobalSetting> GetGlobalJson(long mallID,long pageID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, pageID),
                                Filter.Eq(x => x.MallID, mallID)
                );
            var projection = Projection.Include(x => x.GlobalSetting);
            var pageEn= await base.GetAsync(filter: filter, projection: projection);
            if(pageEn!=null && pageEn.ID > 0)
            {
                return pageEn.GlobalSetting;
            }
            else
            {
                return new PageGlobalSetting();
            }
        }
        #endregion
    }
}
