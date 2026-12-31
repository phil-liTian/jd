using Mc.Mall.Entity;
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
    public class IndexPageRepo :MallSPBaseRepository_Mongo<IndexPage, long>
    {
        /// <summary>
        /// 获取指定商场的首页结构
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexPage> GetByMallID(long mallID, PlatForm pl = PlatForm.WeiXin, PageType pt = PageType.IndexPage)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPage.MallID), mallID), Filter.Eq(nameof(IndexPage.PlatForm), pl), Filter.Eq(nameof(IndexPage.PageType), pt), Filter.Eq(nameof(IndexPage.Status), Status.Normal),Filter.Where(o=>string.IsNullOrEmpty(o.AppId)));
            // 不知道为啥写不等于   按原有的延续
            if (pl != PlatForm.Ali && pl != PlatForm.WeixinMini && pl != PlatForm.AliPayMini && pl != PlatForm.YunShanFuMini)
            {
                filter = Filter.And(Filter.Eq(nameof(IndexPage.MallID), mallID), Filter.Nin(nameof(IndexPage.PlatForm), new[] { PlatForm.Ali, PlatForm.WeixinMini, PlatForm.YunShanFuMini, PlatForm.AliPayMini }), Filter.Eq(nameof(IndexPage.PageType), pt), Filter.Eq(nameof(IndexPage.Status), Status.Normal),Filter.Where(o => string.IsNullOrEmpty(o.AppId)));

                return await base.GetAsync(filter, null, Sort.Descending(m => m.UpdateTime));
            }
            return await base.GetAsync(filter, null, Sort.Descending(m => m.ID));
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="pageID">页面ID</param>
        /// <returns></returns>
        public async Task<IndexPage> GetPage(long pageID)
        {
            var filter = Filter.Eq(x => x.ID, pageID);
            var projection = Projection.Include(x => x.ID).Include(x => x.PageItemList);
            return await base.GetAsync(filter: filter, projection: projection);
        }

        #region 根据ID查询数据
        /// <summary>
        /// 根据ID查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="pageID">草稿页面ID</param>
        /// <returns></returns>
        public async Task<PageGlobalSetting> GetGlobalJson(long mallID,PlatForm platForm,PageType pageType,string appId)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            var elemmaatchFilter = (new FilterDefinitionBuilder<PageApplyPlatform>());
            if (pageType!= PageType.ShoppingIndex)
            {
                filter = Filter.And(filter, 
                                    Filter.ElemMatch(x => x.PageApplyPlatformList,
                                                            elemmaatchFilter.Where(y => y.PlatForm == platForm &&
                                                                               y.PageType == pageType &&
                                                                               y.AppID == appId)
                    ));
            }
            else
            {
                filter = Filter.And(filter, Filter.ElemMatch(x => x.PageApplyPlatformList,
                                                        elemmaatchFilter.Where(y => y.PageType == PageType.ShoppingIndex)));
            }
            var projection = Projection.Include(x => x.GlobalSetting);
            var sort = Sort.Descending(x => x.UpdateTime);
            var pageEn = await base.GetAsync(filter: filter, projection: projection, sort: sort);
            if (pageEn != null && pageEn.ID > 0)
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
