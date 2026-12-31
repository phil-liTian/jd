using MongoDB.Driver;
using MongoDB.Driver.Builders;
using Repository.IEntity;
using ShoppingMall.Entity.Custom.LaXin;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 员工分享活动配置
    /// </summary>
    public class StaffLaXinActConfigRepository : ShoppingMallCustomBaseRep_Mongo<StaffLaXinActConfig, long>
    {
        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="id"></param>
        /// <param name="updateId"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public StaffLaXinActConfig ResetStore(long id, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Qty, 0).Set(x => x.RemainQty, 0)
            .Set(x => x.UpdatorID, updateId).Set(x => x.Updator, updator).Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        public StaffLaXinActConfig UpdateConfig(long id, string batch, int incQty, DateTime startTime, DateTime endTime, int shareQty, long userId, string userName)
        {
            var filter = Filter.Where(x => x.ID == id);
            if (incQty < 0)
            {
                filter &= Filter.Where(x => x.RemainQty >= Math.Abs(incQty));
            }
            var update = Update.Set(t => t.Batch, batch)
         .Set(t => t.StartTime, startTime)
         .Set(t => t.EndTime, endTime)
         .Inc(t => t.Qty, incQty)
         .Set(t => t.ShareQty, shareQty)
         .Inc(t => t.RemainQty, incQty)
         .Set(t => t.UpdateTime, DateTime.Now)
         .Set(t => t.Updator, userName)
         .Set(t => t.UpdatorID, userId);
            return FindOneAndUpdate(filter, update);
        }
    }
}
