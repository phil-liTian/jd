using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo.Custom
{
    public class WineBlessContentTempRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessContentTemp, long>
    {
        public List<WineBlessContentTemp> GetList(long mallID, string roundNo)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.RoundNo == roundNo);
            var sort = Sort.Descending(x => x.CreateTime);
            return GetList(filter, sort: sort);
        }
    }
}
