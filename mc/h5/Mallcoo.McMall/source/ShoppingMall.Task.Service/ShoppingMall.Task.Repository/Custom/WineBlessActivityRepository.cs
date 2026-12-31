using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    public class WineBlessActivityRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActivity, long>
    {
        public WineBlessActivity UpdateLastTime(long mallID, string roundNo, long UID, DateTime now)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ActConfigRoundNo == roundNo && x.UID == UID);
            var update = Update.Set(x => x.LastTime, now).Set(x => x.UpdateTime, now);
            return FindOneAndUpdate(filter, update);
        }
    }
}
