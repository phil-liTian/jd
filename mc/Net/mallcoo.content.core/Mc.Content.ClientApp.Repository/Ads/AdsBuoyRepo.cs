using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel.Ads;
using Mc.Content.Entity;
using Mc.Content.Entity.Ads;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository.Ads
{
    /// <summary>
    /// 浮标广告
    /// </summary>
    public class AdsBuoyRepo : ContentBaseRepository_Mongo<AdsBuoy, long>
    {
        /// <summary>
        /// 根据商场ID查询展示的浮标广告配置数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<AdsBuoy> GetByMallID(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.IsShow,true)
                );
            return await base.GetAsync(filter);
        }
    }
}
