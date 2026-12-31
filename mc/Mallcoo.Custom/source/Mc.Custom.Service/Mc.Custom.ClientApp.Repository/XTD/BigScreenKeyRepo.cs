using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XTD
{
   public class BigScreenKeyRepo : CustomBaseRepository_Mongo<BigScreenKey, long>
    {
        /// <summary>
        /// 根据mallId,DeviceNo
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<BigScreenKey> GetBigScreenKey(long mallID,string deviceNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.DeviceNo == deviceNo.Trim());
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: 1, skip: 0);
            if (list.Count > 0)
            {
                return list[0];
            }
            return null;
        }
    }
}
