using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
   public class MallLableRepo : MallSPBaseRepository_Mongo<MallLable, long>
    {
        public async Task<List<MallLable>> GetListAll(long mallId,bool isAll=false)
        {
            List<FilterDefinition<MallLable>> filterList = new List<FilterDefinition<MallLable>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallId));
            if (!isAll)
            {
                filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            }
            var filter = Filter.And(filterList);
            var list= await GetListAsync(filter);
            return list;
        }

        public async Task<List<MallLable>> GetByName(string strName, long mallId,bool isDel=false)
        {
            List<FilterDefinition<MallLable>> filterList = new List<FilterDefinition<MallLable>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallId));
            filterList.Add(Filter.Eq(x => x.LableName, strName));
            if (!isDel)
            {
                filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            }
            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter);
            return list;
        }


    }
}
