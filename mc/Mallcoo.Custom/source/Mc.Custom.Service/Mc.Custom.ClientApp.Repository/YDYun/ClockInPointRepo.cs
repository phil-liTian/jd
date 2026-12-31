using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YDYun
{
     public class ClockInPointRepo : CustomBaseRepository_Mongo<ClockInPoint, long>
    {
        public async Task<ClockInPoint> GetClockInPoint(long mallID,long id)
        {
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.ID == id && x.Status == Status.Normal && !x.IsDel));
        }

        public async Task<List<ClockInPoint>> GetList(long mallID)
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal, null, x => x.ID, MongoDB.Repository.SortType.Descending);
            return list;
        }

    }





}
