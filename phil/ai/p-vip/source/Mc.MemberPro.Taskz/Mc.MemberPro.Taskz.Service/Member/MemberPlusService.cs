using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 付费会员service
    /// </summary>
    public class MemberPlusService
    {

        #region 初始化
        /// <summary>
        /// 付费会员 - 异步仓储
        /// </summary>
        private readonly MemberPlusRepositoryAsync MemberPlusRepAsync;
        /// <summary>
        /// 付费会员状态变更通知任务 - 异步仓储
        /// </summary>
        private readonly MemberPlusNotifyTaskRepositoryAsync MemberPlusNotifyTaskRepAsync;
        /// <summary>
        /// 付费会员生命周期 - 异步仓储
        /// </summary>
        private readonly MemberPlusLifeCycleRepositoryAsync MemberPlusLifeCycleRepAsync;
        /// <summary>
        /// 付费会员消息通知任务 - 异步仓储
        /// </summary>
        private readonly MemberPlusMessageTaskRepositoryAsync MemberPlusMessageTaskRepAsync;
        /// <summary>
        /// 付费会员配置 - 异步仓储
        /// </summary>
        private readonly MemberPlusConfigRepositoryAsync MemberPlusConfigRepAsync;

        /// <summary>
        /// 消息授权记录异步仓储
        /// </summary>
        private readonly MsgAuthRecordRepositoryAsync MsgAuthRecordRepAsync;

        public MemberPlusService(MemberPlusRepositoryAsync memberPlusRepositoryAsync, MemberPlusNotifyTaskRepositoryAsync memberPlusNotifyTaskRepositoryAsync
            , MemberPlusLifeCycleRepositoryAsync memberPlusLifeCycleRepositoryAsync, MemberPlusMessageTaskRepositoryAsync memberPlusMessageTaskRepositoryAsync
            , MemberPlusConfigRepositoryAsync memberPlusConfigRepositoryAsync, MsgAuthRecordRepositoryAsync msgAuthRecordRepositoryAsync)
        {
            this.MemberPlusRepAsync = memberPlusRepositoryAsync;
            this.MemberPlusNotifyTaskRepAsync = memberPlusNotifyTaskRepositoryAsync;
            this.MemberPlusLifeCycleRepAsync = memberPlusLifeCycleRepositoryAsync;
            this.MemberPlusMessageTaskRepAsync = memberPlusMessageTaskRepositoryAsync;
            this.MemberPlusConfigRepAsync = memberPlusConfigRepositoryAsync;
            this.MsgAuthRecordRepAsync = msgAuthRecordRepositoryAsync;
        }

        #endregion

        #region 付费会员自动过期
        /// <summary>
        /// 获取指定数量的待过期的付费会员实体
        /// </summary>
        /// <param name="mallIDList">商场ID集合</param>
        /// <param name="expireTime">过期时间</param>
        /// <param name="limit">获取条数</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetExpireByTime(List<long> mallIDList, DateTime expireTime, int limit)
        {
            return await MemberPlusRepAsync.GetExpireByTime(mallIDList, expireTime, limit);
        }

        /// <summary>
        /// 获取付费会员表中所有不重复的MallID集合
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetMemberPlusAllMallID()
        {
            return await MemberPlusRepAsync.GetAllMallID();
        }

        /// <summary>
        /// 根据主键集合批量过期付费会员信息
        /// </summary>
        /// <param name="ids">付费会员主键ID集合</param>
        /// <param name="expireTime">过期时间</param>
        /// <returns></returns>
        public async Task ExpireByIDs(List<long> ids, DateTime expireTime)
        {
            await MemberPlusRepAsync.ExpireByIDs(ids, expireTime);
        }
        #endregion

        /// <summary>
        /// 批量增加付费会员通知任务
        /// </summary>
        /// <param name="memberPlusNotifyTaskList">付费会员通知任务实体集合</param>
        /// <returns></returns>
        public async Task AddNotifyTaskBatch(List<MemberPlusNotifyTask> memberPlusNotifyTaskList)
        {
            await MemberPlusNotifyTaskRepAsync.AddBatch(memberPlusNotifyTaskList);
        }

        /// <summary>
        /// 批量获取待处理的付费会员通知任务
        /// </summary>
        /// <param name="limit">每次获取条数</param>
        /// <param name="executeCount">重试次数</param>
        /// <returns></returns>
        public async Task<List<MemberPlusNotifyTask>> GetListByWait(int limit, int executeCount)
        {
            return await MemberPlusNotifyTaskRepAsync.GetListByWait(limit, executeCount);
        }

        /// <summary>
        /// 完成付费会员通知任务
        /// </summary>
        /// <param name="entity">付费会员通知任务实体</param>
        /// <returns></returns>
        public async Task FinishNotifyTask(MemberPlusNotifyTask entity)
        {
            await MemberPlusNotifyTaskRepAsync.FinishTask(entity);
        }

        /// <summary>
        /// 批量新增付费会员生命周期数据
        /// </summary>
        /// <param name="memberPlusLifeCycleList">付费会员生命周期实体集合</param>
        /// <returns></returns>
        public async Task AddLifeCycleBatch(List<MemberPlusLifeCycle> memberPlusLifeCycleList)
        {
            await MemberPlusLifeCycleRepAsync.AddBatch(memberPlusLifeCycleList);
        }


        /// <summary>
        /// 根据主键集合批量获取付费会员信息
        /// </summary>
        /// <param name="ids">付费会员主键ID集合</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetMemberPlusListByIDs(List<long> ids)
        {
            return await MemberPlusRepAsync.GetListByIDs(ids);
        }

        /// <summary>
        /// 分页获取即将过期的付费会员集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="expireStartTime">付费会员即将过期开始时间</param>
        /// <param name="expireEndTime">付费会员即将过期结束时间</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页条数</param>
        /// <returns></returns>
        public async Task<List<MemberPlus>> GetMemberPlusListByBeAboutToExpire(long mallID, DateTime expireStartTime, DateTime expireEndTime, int pageIndex, int pageSize)
        {
            return await MemberPlusRepAsync.GetListByBeAboutToExpire(mallID, expireStartTime, expireEndTime, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取付费会员通知任务表中所有不重复的MallID
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMessageTaskMallID()
        {
            return await MemberPlusMessageTaskRepAsync.GetAllMallID();
        }

        /// <summary>
        /// 批量增加等待处理的任务
        /// </summary>
        /// <param name="memberPlusMessageTaskList">付费会员消息通知任务实体集合</param>
        /// <returns></returns>
        public async Task AddMessageTaskBatch(IEnumerable<MemberPlusMessageTask> memberPlusMessageTaskList)
        {
            await MemberPlusMessageTaskRepAsync.AddBatch(memberPlusMessageTaskList);
        }

        /// <summary>
        /// 批量获取付费会员集合在今天所有的推送记录集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="memberPlusIDs">付费会员ID集合</param>
        /// <returns></returns>
        public async Task<List<MemberPlusMessageTask>> GetMessageListByMPlusIDAndDay(long mallID, IEnumerable<long> memberPlusIDs)
        {
            return await MemberPlusMessageTaskRepAsync.GetListByMPlusIDAndDay(mallID, memberPlusIDs);
        }

        /// <summary>
        /// 批量获取待处理的付费会员通知任务
        /// </summary>
        /// <param name="limit">每次获取条数</param>
        /// <param name="executeCount">重试次数</param>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<List<MemberPlusMessageTask>> GetMessageListByWait(List<long> mallIDList, int limit, int executeCount)
        {
            return await MemberPlusMessageTaskRepAsync.GetListByWait(mallIDList, limit, executeCount);
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity">付费会员通知任务实体</param>
        /// <returns></returns>
        public async Task FinishMessageTask(MemberPlusMessageTask entity)
        {
            await MemberPlusMessageTaskRepAsync.FinishTask(entity);
        }

        /// <summary>
        /// 获取指定商场的付费会员配置实体
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<MemberPlusConfig> GetConfigByMallID(long mallID)
        {
            return await MemberPlusConfigRepAsync.GetByMallID(mallID);
        }

        /// <summary>
        /// 获取指定商场集合的付费会员配置实体集合
        /// </summary>
        /// <param name="mallIDList">商场ID集合</param>
        /// <returns></returns>
        public async Task<List<MemberPlusConfig>> GetConfigListByMallIDs(IEnumerable<long> mallIDList)
        {
            return await MemberPlusConfigRepAsync.GetListByMallIDs(mallIDList);
        }

        /// <summary>
        /// 根据关联ID集合，批量获取对应的授权记录
        /// </summary>
        /// <param name="refIDs">关联ID集合</param>
        /// <returns></returns>
        public async Task<List<MsgAuthRecord>> ListMsgAuthRecordByRefIDs(IEnumerable<string> refIDs)
        {
            return await MsgAuthRecordRepAsync.ListByRefIDs(refIDs);
        }
    }
}
