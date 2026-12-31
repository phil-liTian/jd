using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class ActivityBillingTaskRepo : MallBase_OPLog_Repository_Mongo<ActivityBillingTask, long>
    {
        public async Task ClearOldData()
        {
            var filter = Filter.Lt(x => x.CreateTime, DateTime.Now.AddMonths(-3));
            await base.DeleteManyAsync(filter);
        }

        public async Task ResetTask(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.Status, Enum.PromotionTaskStatus.Queue)
                               .Set(x => x.TryCount, 10)
                               .Set(x => x.Desc,"");
            await base.FindOneAndUpdateAsync(filter:filter,update:update);
        }
    }
}
