using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 首页滚屏数据
    /// </summary>
    public class FocusPhotosRepo : MallSPBaseRepository_Mongo<FocusPhotos, long>
    {
        /// <summary>
        /// 获取首页滚屏数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<FocusPhotos> GetByMallID(long mallID)
        {
            var filter = Filter.And(Filter.Where(x => x.MallID == mallID && x.Status == Enum.Status.Normal));
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 获取首页滚屏数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<FocusPhotos> GetByMallIDAndShopID(long mallID, long shopID)
        {
            var filter = Filter.And(Filter.Where(x => x.MallID == mallID && x.ShopID == shopID && x.Status == Enum.Status.Normal));
            return await base.GetAsync(filter);
        }
    }
}
