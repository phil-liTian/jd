using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;

namespace Mc.Mall.Repository
{
    public class InternationalMobileCodeRepo:MallSPBaseRepository_Mongo<InternationalMobileCode,long>
    {
        public async Task<List<InternationalMobileCode>> GetList(List<long> IDList)
        {
            var filterList = new List<FilterDefinition<InternationalMobileCode>>();
            if (IDList != null && IDList.Count > 0)
            {
                filterList.Add(Filter.In(x => x.ID, IDList));
            }

            var filter = Filter.And(filterList);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.Order));
            return list;
        }
    }
}
