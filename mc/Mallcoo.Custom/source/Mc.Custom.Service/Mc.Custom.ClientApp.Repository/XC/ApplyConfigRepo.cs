using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XC
{
    /// <summary>
    /// 新城吾悦 报名配置
    /// </summary>
    public class ApplyConfigRepo : CustomBaseRepository_Mongo<ApplyConfig, long>
    {
        /// <summary>
        /// 获取报名配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ApplyConfig> GetApplyConfigByMallID(long mallID,long aid)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == aid));//&& x.Status == Enum.XC.ActivitieApplyStatus.OnLine
        }


    }
}
