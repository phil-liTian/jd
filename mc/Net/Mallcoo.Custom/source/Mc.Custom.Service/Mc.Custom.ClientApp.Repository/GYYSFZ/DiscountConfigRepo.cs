using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Discount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.GYYSFZ
{
    public class DiscountConfigRepo : CustomBaseRepository_Mongo<DiscountConfig, long>
    {

        /// <summary>
        /// 查找商场会员等级折扣信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<DiscountConfig> GetDiscountConfigByMallID(long mallID)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID));
        }

    }
}
