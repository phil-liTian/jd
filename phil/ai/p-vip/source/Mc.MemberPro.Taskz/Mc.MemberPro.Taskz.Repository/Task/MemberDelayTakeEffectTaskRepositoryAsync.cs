using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 付费会员延迟生效任务表 仓储
    /// </summary>
    public class MemberDelayTakeEffectTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberDelayTakeEffectTask, string>
    {
        /// <summary>
        /// 获取一待处理的任务
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<List<MemberDelayTakeEffectTask>> GetWaitList(int limit, int maxCount)
        {
            //已经到了生效时间，且还未执行成功、也未达到最大执行次数、并且在最近 3 分钟内没有执行过，则需要处理
            var filter = Filter.Where(x => !x.Finish && x.MemberPlusEnableTime <= DateTime.Now && x.Count < maxCount
            && x.UpdateTime <= DateTime.Now.AddMinutes(-3));
            return await GetListAsync(filter, limit: limit);
        }

        /// <summary>
        /// 指定任务成功
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task Success(string id, string desc)
        {
            await Finish(id, true, desc);
        }

        /// <summary>
        /// 指定订单的任务成功
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="desc">执行描述</param>
        /// <returns></returns>
        public async Task OrderSuccess(long orderId, string desc)
        {
            var filter = Filter.Where(x => x.OrderID == orderId);
            var update = Update.Set(x => x.Finish, true).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 任务失败
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task Fail(string id, string desc)
        {
            await Finish(id, false, desc);
        }

        /// <summary>
        /// 结束指定任务
        /// </summary>
        /// <param name="id">任务ID</param>
        /// <param name="finish">任务是否要结束</param>
        /// <param name="desc">任务描述</param>
        /// <returns></returns>
        private async Task Finish(string id, bool finish, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.Finish, finish).Inc(x => x.Count, 1).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
