using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
    public class XTDGrouponConfigRepo : CustomBaseRepository_Mongo<XTDGrouponConfig, long>
    {
        /// <summary>
        /// 根据mallId,DeviceNo
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<XTDGrouponConfig> GetConfig(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status== PublishStatus.Publish&&x.IsDel==false);
            var sort = Sort.Descending(x => x.UpdateTime);
            return await base.GetAsync(filter, null, sort);
        }
    }
}
