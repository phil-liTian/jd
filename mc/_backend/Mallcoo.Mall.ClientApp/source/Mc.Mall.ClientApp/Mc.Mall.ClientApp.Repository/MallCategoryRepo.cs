using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 业态
    /// </summary>
    public class MallCategoryRepo : MallSPBaseRepository_Mongo<MallCategory, long>
    {
        //public async Task<List<MallCategory>> GetList(long mallID)
        //{
        //    var filter = Filter.And(Filter.Eq(nameof(MallCategory.MallID), mallID), Filter.Eq(nameof(MallCategory.Status), Status.Normal));
        //    return await GetListAsync(filter);
        //}
    }
}
