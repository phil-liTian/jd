using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YDYun
{
        public class FocusPhotosRepo : CustomBaseRepository_Mongo<FocusPhoto, long>
    {

        public async Task<List<FocusPhoto>> GetList(long mallID, Module module = Module.YDYun,string funcCode="")
        {
            var list = await base.GetListAsync(x => x.MallID == mallID && !x.IsDel && x.Status == Mc.Mall.Enum.Status.Normal && x.FuncCode == funcCode, null, x => x.Rank, MongoDB.Repository.SortType.Descending);
            return list;
        }

    }
}
