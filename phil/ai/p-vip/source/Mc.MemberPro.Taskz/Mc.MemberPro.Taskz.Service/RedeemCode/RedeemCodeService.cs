using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.MemberPro.MP.Repository;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 兑换码 service
    /// </summary>
    public class RedeemCodeService
    {
        #region 初始化

        /// <summary>
        /// 付费会员兑换码记录
        /// </summary>
        private readonly RedeemCodeRepoAsync RedeemCodeRepoAsync;

        /// <summary>
        /// 付费会员兑换码明细 - 异步
        /// </summary>
        private readonly RedeemCodeDetailRepoAsync RedeemCodeDetailRepoAsync;

        /// <summary>
        /// 付费会员兑换码明细 - 同步
        /// </summary>
        private readonly RedeemCodeDetailRepo RedeemCodeDetailRepo;

        /// <summary>
        /// 付费会员兑换码自动生成任务表
        /// </summary>
        private readonly RedeemCodeGenerateTaskRepAsync RedeemCodeGenerateTaskRepAsync;

        public RedeemCodeService(RedeemCodeRepoAsync redeemCodeRepoAsync, RedeemCodeDetailRepoAsync redeemCodeDetailRepoAsync
            , RedeemCodeDetailRepo redeemCodeDetailRepo, RedeemCodeGenerateTaskRepAsync redeemCodeGenerateTaskRepAsync)
        {
            this.RedeemCodeRepoAsync = redeemCodeRepoAsync;
            this.RedeemCodeDetailRepoAsync = redeemCodeDetailRepoAsync;
            this.RedeemCodeDetailRepo = redeemCodeDetailRepo;
            this.RedeemCodeGenerateTaskRepAsync = redeemCodeGenerateTaskRepAsync;
        }
        #endregion

        /// <summary>
        /// 获取需要进行完成的兑换码生成任务
        /// </summary>
        /// <param name="limit">每次获取的条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCodeGenerateTask>> GetRedeemCodeGenerateTask(int limit)
        {
            return await RedeemCodeGenerateTaskRepAsync.GetListByActive(limit);
        }

        /// <summary>
        /// 批量新增兑换码
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        /// <returns></returns>
        public void RedeemCodeDetailAddBatch(List<RedeemCodeDetail> redeemCodeDetailList)
        {
            RedeemCodeDetailRepo.AddBatch(redeemCodeDetailList);
        }

        /// <summary>
        /// 批量更新 
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        /// <param name="uniqueCode"></param>
        /// <returns></returns>
        public async Task<bool> RedeemCodeUpdateBatch(List<RedeemCodeDetail> redeemCodeDetailList, Dictionary<long, string> uniqueCode)
        {
            BulkWriteResult result = await RedeemCodeDetailRepo.UpdateBatch(redeemCodeDetailList, uniqueCode);

            return true;
        }

        /// <summary>
        /// 完成兑换码生成任务
        /// </summary>
        /// <param name="ids">兑换码过期任务主键集合</param>
        /// <returns></returns>
        public async Task TaskComplete(List<string> ids, long RedeemCodeID=0)
        {
            await RedeemCodeGenerateTaskRepAsync.TaskComplete(ids);

            if (RedeemCodeID != 0)
            {
                await RedeemCodeRepoAsync.RedeemCodeGenerateComplete(RedeemCodeID);
            }
        }

        /// <summary>
        /// 获取兑换码生成记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID"></param>
        /// <returns></returns>
        public async Task<RedeemCode> GetRedeemCode(long mallID, long redeemCodeID)
        {
            return await RedeemCodeRepoAsync.GetOne(mallID, redeemCodeID);
        }

        /// <summary>
        /// 获取兑换码明细总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="redeemCodeID"></param>
        /// <returns></returns>
        public long GetRedeemCodeDetailCode(long mallID, long redeemCodeID)
        {
            return RedeemCodeDetailRepo.GetCount(mallID, redeemCodeID);
        }

        /// <summary>
        /// 获取需要进行过期的兑换码ID
        /// </summary>
        /// <param name="limit">每次获取的条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCodeDetail>> GetRedeemCodeDetailExpire(int limit)
        {
            return await RedeemCodeDetailRepoAsync.GetListByExpire(limit);
        }

        /// <summary>
        /// 获取 状态 = 未兑换，但是没有RedeemCode兑换码的数据
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<RedeemCodeDetail>> GetNullCodeList(int limit)
        {
            return await RedeemCodeDetailRepoAsync.GetNullCodeList(limit);
        }
        
        /// <summary>
        /// 获取需要进行过期的兑换码记录ID
        /// </summary>
        /// <param name="limit">每次获取的条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCode>> GetRedeemCodeExpire(int limit)
        {
            return await RedeemCodeRepoAsync.GetListByExpire(limit);
        }

        /// <summary>
        /// 根据ID获取兑换码
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<RedeemCode>> GetListByIds(List<long> ids)
        {
            return await RedeemCodeRepoAsync.GetListByIds(ids);
        }

        /// <summary>
        /// 批量更新已经过期的兑换码明细
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RedeemCodeDetailExpire(List<long> ids)
        {
            await RedeemCodeDetailRepoAsync.RedeemCodeDetailExpire(ids);
        }

        /// <summary>
        /// 批量更新已经过期的兑换码生成记录
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RedeemCodeExpire(List<long> ids)
        {
            await RedeemCodeRepoAsync.RedeemCodeExpire(ids);
        }
    }
}
