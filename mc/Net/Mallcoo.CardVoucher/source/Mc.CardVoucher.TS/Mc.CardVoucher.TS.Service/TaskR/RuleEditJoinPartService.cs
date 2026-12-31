using Mc.CardVoucher.Entity;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.Rule;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.HF.ContractModels;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.TaskR
{
    /// <summary>
    /// 券模板变更适用商场任务
    /// </summary>
    public class RuleEditJoinPartService
    {
        #region GetInstance
        private static Lazy<RuleEditJoinPartService> _lazy = new Lazy<RuleEditJoinPartService>(() => { return new RuleEditJoinPartService(); });
        public static RuleEditJoinPartService GetInstance => _lazy.Value;
        private RuleEditJoinPartService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券模板变更适用商场任务 - 异步仓储
        /// </summary>
        private RuleEditJoinPartTaskRepositoryAsync rejrTaskRepAsync = RepositoryContainer.Resolve<RuleEditJoinPartTaskRepositoryAsync>();

        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券模板 - 异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRepAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每批次获取的任务条数
        /// </summary>
        private const int LIMIT = 20;

        /// <summary>
        /// 每批次修改的券数据数量
        /// </summary>
        private const int BATCH_UPDATE_COUNT = 2000;


        public async Task<JobResponse<string>> Start()
        {
            //获取一批需要处理的任务
            var taskList = await rejrTaskRepAsync.GetWait(LIMIT);
            if (taskList == null || taskList.Count == 0)
            {
                return JobResponse.Ok(null, "未找到需执行的任务");
            }

            //获取任务对应的券模板
            List<CardVoucherRule> ruleList = await cvrRepAsync.GetListByIDList(taskList.Select(x => x.CVRID).ToList());

            foreach (var task in taskList)
            {
                CardVoucherRule rule = ruleList.First(x => x.ID == task.CVRID);

                await JoinMallIDUpdate(task, rule);

                await rejrTaskRepAsync.Finish(task.ID);
            }

            return JobResponse.Ok(null, $"本次共处理 {taskList.Count} 条任务");
        }

        /// <summary>
        /// 变更适用商场
        /// </summary>
        /// <param name="task">任务实体</param>
        /// <param name="rule">券模板实体</param>
        /// <returns></returns>
        private async Task JoinMallIDUpdate(RuleEditJoinPartTask task, CardVoucherRule rule)
        {
            //获取券模板对应的所有券ID
            List<CardVoucherInfo> couponList = await cviRepAsync.GetIDsByCVRIDs(task.UpdateCVRIDList);
            if (couponList.Count == 0) { return; }
            List<long> couponIDs = couponList.Select(x => x.ID).ToList();

            //获取JoinMallIDList
            List<long> joinMallIDList = rule.JoinMallList.Select(x => x.ID).ToList();

            #region 分批次刷新券数据
            //当前批次的券ID集合
            List<long> subCouponIDs = new List<long>(BATCH_UPDATE_COUNT);
            for (int i = 0; i < couponIDs.Count; i++)
            {
                subCouponIDs.Add(couponIDs[i]);

                if (subCouponIDs.Count == BATCH_UPDATE_COUNT || i == (couponIDs.Count - 1))
                {
                    await cviRepAsync.UpdateJoinMallIDList(subCouponIDs, joinMallIDList);
                    subCouponIDs.Clear();
                }
            }
            #endregion
        }
    }
}
