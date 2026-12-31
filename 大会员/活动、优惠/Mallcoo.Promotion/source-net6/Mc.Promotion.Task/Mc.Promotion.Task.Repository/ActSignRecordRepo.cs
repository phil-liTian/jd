using Mc.Promotion.ActivityEntity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 报名提醒
    /// </summary>
    public class ActSignRecordRepo : MallSPBaseRepository_Mongo<ActSignRecord, long>
    {

        #region 商场下是否存在用户报名提醒的数据
        public async Task<bool> IsExists(long userId,long mallId)
        {
            var filter = Filter.And(
                               Filter.Eq(x => x.UserID, userId),
                               Filter.Eq(x => x.MallID, mallId)
               );
            return await base.ExistsAsync(filter);
        }
        #endregion

        #region 增加提醒数据
        /// <summary>
        /// 增加提醒数据
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task Add(ActSignRecord record)
        {
            record.CreateTime = DateTime.Now;
            record.UpdateTime = DateTime.Now;
            await base.InsertAsync(record);
        }

        #endregion

        #region 修改提醒状态
        /// <summary>
        /// 修改提醒状态
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="isRemind"></param>
        /// <returns></returns>
        public async Task UpdateRemaind(long userId, long mallId,bool isRemind)
        {
            var filter = Filter.And(
                              Filter.Eq(x => x.UserID, userId),
                              Filter.Eq(x => x.MallID, mallId)
              );
            var update = Update.Set(x => x.IsRemaind, isRemind);
            await base.UpdateOneAsync(filter:filter, update: update);
        }

        #endregion

        #region 是否需要提醒
        /// <summary>
        /// 是否需要提醒
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<bool> GetIsNeedRemaind(long userId,long mallId)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.UserID,userId),
                                Filter.Eq(x => x.MallID,mallId),
                                Filter.Eq(x => x.IsRemaind,true)
                );
            return await base.ExistsAsync(filter);
        }
        #endregion



    }
}
