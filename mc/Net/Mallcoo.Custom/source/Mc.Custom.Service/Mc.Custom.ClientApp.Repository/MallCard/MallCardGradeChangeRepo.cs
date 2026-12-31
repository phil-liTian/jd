using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.MallCard;
using Mc.Custom.Enum.MallCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.MallCard
{
    public class MallCardGradeChangeRepo : CustomBaseRepository_Mongo<MallCardGradeChange, long>
    {
        /// <summary>
        /// 取最新记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<MallCardGradeChange> GetAsync(long mallId, long uid)
        {
            return await GetAsync(Filter.Where(o => o.MallID == mallId && o.UID == uid), sort: Sort.Descending(o => o.ID));
        }

        public async Task<List<MallCardGradeChange>> GetListAsync(long mallId, long uid, GradeChangeType? type = null)
        {
            if (type.HasValue)
            {
                return await GetListAsync(o => o.MallID == mallId && o.UID == uid && o.Type == type, sortType: MongoDB.Repository.SortType.Descending);
            }
            else
            {
                return await GetListAsync(o => o.MallID == mallId && o.UID == uid, sortExp: o => o.GradeChangeTime, sortType: MongoDB.Repository.SortType.Descending);
            }
        }
    }
}
