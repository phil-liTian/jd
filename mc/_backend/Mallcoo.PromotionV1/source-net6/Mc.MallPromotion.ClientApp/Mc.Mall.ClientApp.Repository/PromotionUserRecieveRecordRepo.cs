using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using MongoDB.Driver.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 领取记录任务表
    /// </summary>
    public class PromotionUserReceiveOrderRepo : MallSPBaseRepository_Mongo<PromotionUserReceiveOrder, long>
    {
        #region 查询此次操作中是否有正在进行的任务数据
        /// <summary>
        /// 查询此次操作中是否有正在进行的任务数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="picmIdList">领取券投放ID集合</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long mallID,long promotionID,long userID,List<long> picmIdList)
        {
            var filter = Filter.And(
                         Filter.Eq(x => x.MallID, mallID),
                         Filter.Eq(x => x.PromotionID, promotionID),
                         Filter.Eq(x => x.UserID, userID),
                         Filter.Or(
                                 Filter.Eq(x => x.ExecuteStatus, Enum.PromotionExecuteStatus.Queue),
                                 Filter.And(Filter.Eq(x => x.ExecuteStatus, Enum.PromotionExecuteStatus.Executing),Filter.Gt(x =>x.ReceiveTime,DateTime.Now.AddDays(-1)))
                                 ),
                        //Filter.ElemMatch(x => x.PICMIDList, (new FilterDefinitionBuilder<long>()).Where(y => picmIdList.Contains(y)))
                        Filter.AnyIn(x => x.PICMIDList, picmIdList)
                ) ;
            var projection = Projection.Include(x=>x.ID);
            return (await base.GetAsync(filter: filter, projection: projection)) != null;
        }

        #endregion

    }
}
