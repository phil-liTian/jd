using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Enum.PageBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 主页结构
    /// </summary>
    public class IndexPageRepo : MallSPBaseRepository_Mongo<IndexPage, long>
    {
        /// <summary>
        /// 获取指定商场的首页结构
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexPage> GetByMallID(long mallID, PlatForm pl = PlatForm.WeiXin, PageType pt = PageType.IndexPage)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexPage.MallID), mallID), Filter.Eq(nameof(IndexPage.PlatForm), pl), Filter.Eq(nameof(IndexPage.PageType), pt), Filter.Eq(nameof(IndexPage.Status), Status.Normal));
            if (pl != PlatForm.Ali&&pl != PlatForm.WeixinMini)
            {
                filter = Filter.And(Filter.Eq(nameof(IndexPage.MallID), mallID), Filter.Nin(nameof(IndexPage.PlatForm),new[] { PlatForm.Ali ,PlatForm.WeixinMini}), Filter.Eq(nameof(IndexPage.PageType), pt), Filter.Eq(nameof(IndexPage.Status), Status.Normal));
            }
            return await base.GetAsync(filter, null, Sort.Descending(m => m.ID));
            //return await base.GetAsync(x => x.MallID == mallID && x.Status == Enum.Status.Normal,sort:Sort.Descending(m => m.ID));
        }
    }
}
