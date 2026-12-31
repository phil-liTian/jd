using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YXCMEGA
{
    public class AncillaryInfoSettingRepo : CustomBaseRepository_Mongo<YXCAncillaryInfoSetting, long>
    {
        /// <summary>
        ///获取配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<YXCAncillaryInfoSetting> GetAncillaryInfoSetting(long mallId)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallId ));
        }
    }



    /// <summary>
    /// 信息收集表
    /// </summary>
    public class YXCAncillaryInfoRepo : CustomBaseRepository_Mongo<YXCAncillaryInfo, long>
    {


    }

}
