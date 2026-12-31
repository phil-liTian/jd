using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class LongPictureRepo : CustomBaseRepository_Mongo<LongPicture, long>
    {
        public async Task<List<LongPicture>> GetLongListAsync(long mallID, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID == mallID && !o.IsDel);
            //var nowDate = DateTime.Now;
            //filter = Filter.And(filter, Filter.Lte(e => e.ShowTimeStart, nowDate));
            //filter = Filter.And(filter, Filter.Gte(e => e.ShowTimeEnd, nowDate));

            var sort = Sort.Descending(x => x.ID);
            return await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
        }


    }

}
