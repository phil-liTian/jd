using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 导航条
    /// </summary>
    public class IndexNavigatorRepo : MallSPBaseRepository_Mongo<IndexNavigator, long>
    {
        /// <summary>
        /// 根据商场ID获取导航条
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IndexNavigator> GetByMallID(long mallID, PlatForm pl = PlatForm.WeiXin)
        {
            var filter = Filter.And(Filter.Eq(nameof(IndexNavigator.MallID), mallID), Filter.Eq(nameof(IndexPage.PlatForm), pl));
            if (pl != PlatForm.Ali)
            {
                filter = Filter.And(Filter.Eq(nameof(IndexNavigator.MallID), mallID), Filter.Ne(nameof(IndexPage.PlatForm), PlatForm.Ali));
            }
            return await base.GetAsync(filter, null, Sort.Descending(x => x.ID));
        }
    }
}
