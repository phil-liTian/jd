using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 活动、优惠标签
    /// </summary>
    public class ActivityInfoRepo : MallSPBaseRepository_Mongo<ActivityInfo, long>
    {
        #region 根据活动ID查询
        /// <summary>
        /// 根据活动ID查询
        /// </summary>
        /// <param name="actID"></param>
        /// <returns></returns>
        public async Task<ActivityInfo> GetByActID(long actID)
        {
            var filter = Filter.Eq(x => x.ActID, actID);
            var update = Update.Set(x => x.Remark, "");
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion

        #region 修改
        /// <summary>
        /// 修改标签
        /// </summary>
        /// <param name="activityInfo"></param>
        /// <returns></returns>
        public async Task<ActivityInfo> ModifyActInfo(ActivityInfo activityInfo)
        {
            var filter = Filter.Eq(x => x.ID, activityInfo.ID);
            var update = Update.Set(x => x.Updator, activityInfo.Updator)
                               .Set(x => x.UpdatorID, activityInfo.UpdatorID)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.ActLabelList, activityInfo.ActLabelList)
                               ;
            return await base.FindOneAndUpdateAsync(filter, update);
        }
        #endregion
    }
}
