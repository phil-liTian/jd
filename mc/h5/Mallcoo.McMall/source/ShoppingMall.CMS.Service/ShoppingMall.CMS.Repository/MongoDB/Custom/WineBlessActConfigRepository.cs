using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 酉无送祝福活动配置仓储
    /// </summary>
    public class WineBlessActConfigRepository : ShoppingMallCustomBaseRep_Mongo<WineBlessActConfig, long>
    {
        public int GetMaxRoundNo(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var projection = Projection.Include(x => x.ID).Include(x => x.RoundNo);
            var sort = Sort.Descending(x => x.RoundNo);

            var entity = Get(filter, projection, sort);

            if (entity == null)
            {
                return 0;
            }

            if (int.TryParse(entity.RoundNo, out int no))
            {
                return no;
            }

            return 0;
        }

        public WineBlessActConfig GetByRoundNo(long mallID, string roundNo)
        {
            return Get(x => x.MallID == mallID && x.RoundNo == roundNo);
        }

        public void Add(WineBlessActConfig config)
        {
            Insert(config);
        }

        public WineBlessActConfig UpdateOne(long mallID, string roundNo, int userLimitCount, DateTime actStartTime, DateTime actEndTime, long updateId, string updator)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.RoundNo == roundNo);

            var update = Update.Set(x => x.UserLimitCount, userLimitCount)
                .Set(x => x.ActStartTime, actStartTime)
                .Set(x => x.ActEndTime, actEndTime)
                .Set(x => x.UpdatorID, updateId)
                .Set(x => x.Updator, updator)
                .Set(x => x.UpdateTime, DateTime.Now);

            return FindOneAndUpdate(filter, update);
        }

        public List<WineBlessActConfig> GetList(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var sort = Sort.Descending(x => x.RoundNo);
            return GetList(filter, sort: sort);
        }

        public bool ExistsByActTime(long? id, long mallID, DateTime actStartTime, DateTime actEndTime)
        {
            var filter = Filter.Where(x => x.MallID == mallID &&
            !(actEndTime < x.ActStartTime || actStartTime > x.ActEndTime));
            if (id.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.ID != id.Value));
            }
            return Exists(filter);
        }
    }
}
