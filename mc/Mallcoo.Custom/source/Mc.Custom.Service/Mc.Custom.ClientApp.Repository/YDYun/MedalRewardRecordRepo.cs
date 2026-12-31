using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YDYun
{
    public class MedalRewardRecordRepo : CustomBaseRepository_Mongo<Medal, long>
    {
        /// <summary>
        /// 查找勋章奖励
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<List<Medal>> GetMedalRewardRecordByID(long mallID, long medalId)
        {
            return await base.GetListAsync(Filter.Where(x => x.MallID == mallID && x.ID == medalId));
        }
    }
}
