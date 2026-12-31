using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Repository
{
    /// <summary>
    /// 积分退还任务表
    /// </summary>
    public class BonusReturnRepo : MallSPBaseRepository_Mongo<BonusReturn, string>
    {
        /// <summary>
        /// 查询待处理数据
        /// </summary>
        /// <param name="executeCount"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<BonusReturn>> GetPageList(int executeCount,int pageSize)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.Status, Mall.Enum.Status.Normal),
                                Filter.Lt(x => x.ExcuteCount,executeCount)
                );
            return await base.GetListAsync(filter:filter,limit:pageSize);
        }

        /// <summary>
        /// 处理成功
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task ReturnBonusSuccess(string brID, string request, string response)
        {
            await base.UpdateOneAsync(x => x.ID == brID,Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Status, Mall.Enum.Status.Deleted).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 积分退还结果失败处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task ReturnBonusFail(string brID, string request, string response)
        {
            await base.UpdateOneAsync(x => x.ID == brID, Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, 1));
        }
    }
}
