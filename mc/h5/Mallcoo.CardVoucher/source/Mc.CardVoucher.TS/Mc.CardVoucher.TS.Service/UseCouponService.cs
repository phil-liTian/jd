using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.TaskR;
using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service
{
    /// <summary>
    /// 券核销相关service
    /// </summary>
    public class UseCouponService
    {
        #region GetInstance
        private static Lazy<UseCouponService> _lazy = new Lazy<UseCouponService>(() => { return new UseCouponService(); });
        public static UseCouponService GetInstance => _lazy.Value;
        private UseCouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 核销接口后续流程补全任务 - 异步仓储
        /// </summary>
        private ChangeCouponFollowUpTaskRepositoryAsync ccfutRepAsync => RepositoryContainer.Resolve<ChangeCouponFollowUpTaskRepositoryAsync>();

        /// <summary>
        /// 券生命周期-异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync coRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>(); 

        /// <summary>
        /// 券表的用户信息补全任务
        /// </summary>
        private CouponUserComplementTaskRepositoryAsync cuctRepAsync => RepositoryContainer.Resolve<CouponUserComplementTaskRepositoryAsync>();
        #endregion



        #region 核销接口后续步骤补全
        /// <summary>
        /// 核销接口后续步骤补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> UseCouponFollowUp(JobRequestString request)
        {
            #region 获取对应任务数据
            var task = await ccfutRepAsync.GetByLock(request.Data);
            if (task == null) { return await TaskExistsHandle(request.Data); }
            #endregion

            #region 获取对应批次的券集合数据
            List<CardVoucherInfo> couponList = await couponRepAsync.GetListByFollowUp(task.CouponIDList);
            if (couponList.Count == 0) { return JobResponse.Bad(request.Data, "未获取到对应券数据"); }
            #endregion

            #region 做核销接口后续流程补全
            //做核销接口后续流程补全
            await FollowUp(couponList, task.ChangeChannel, task.ChangePlatform, task.ChangePeopleID, task.ChangePeople);
            #endregion

            #region 完成任务
            await ccfutRepAsync.Finish(task.ID);
            #endregion

            //返回任务执行成功结果
            return JobResponse.Ok(task.ID, string.Format("任务执行成功，共处理{0}条券数据", couponList.Count));
        }

        #region 没有锁定到的任务返回结果处理
        /// <summary>
        /// 没有锁定到的任务返回结果处理
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskExistsHandle(string taskID)
        {
            bool taskExists = await ccfutRepAsync.ExistsByID(taskID);
            if (taskExists)
            {
                //如果任务还存在，则表示已经被锁住了，本次无法执行
                return JobResponse.Bad(taskID, "任务已锁住，本次无法执行");
            }
            else
            {
                return JobResponse.Ok(taskID, "未找到到对应任务，直接完成");
            }
        }
        #endregion

        #region 增加核销统计，创建券生命周期及其它
        /// <summary>
        /// 增加核销统计，创建券生命周期及其它
        /// </summary>
        /// <param name="couponList">核销成功的券集合</param>
        /// <param name="changeChannel">核销渠道</param>
        /// <param name="changePlatform">核销平台</param>
        /// <param name="changePeopleID">核销用户ID</param>
        /// <param name="changePeople">核销用户名</param>
        /// <returns></returns>
        private async Task FollowUp(List<CardVoucherInfo> couponList, CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform
            , long changePeopleID, string changePeople)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            var coList = new List<CouponLifeCycle>();
            List<CouponUserComplementTask> mctList = new List<CouponUserComplementTask>();
            CouponLifeCycle co = null;
            foreach (var cvi in couponList)
            {
                //核销操作方
                var verifiType = CouponBusiness.GetOperaType(cvi.Verification);

                #region 新增核销统计（V2）
                await StatisticsService.GetInstance.VerifyStatistics_Count(cvi.OperatorMallID, cvi.OperatorShopID, cvi.CouponCenterRuleID, changePeopleID, changePeople, verifiType);
                #endregion

                #region 核销变更记录
                co = new CouponLifeCycle();
                co.CardVoucherInfoID = cvi.ID;
                co.CardVoucherRuleID = cvi.CouponCenterRuleID;
                co.ChangeChannel = changeChannel;
                co.ChangePeopleID = changePeopleID;
                co.ChangePeople = changePeople;
                co.UserID = cvi.UserID;
                co.ChangePlatform = changePlatform;
                co.ChangeTime = DateTime.Now;
                co.ChangeType = CouponChangeType.Use;
                co.MallID = cvi.MallID;
                co.OperatMallID = cvi.OperatorMallID;
                co.OperatMallName = cvi.OperatorMallName;
                #region 核销方记录
                co.OperationType = verifiType;
                co.ShopID = cvi.OperatorShopID;
                #endregion
                coList.Add(co);
                #endregion
                #region 卡券用户信息补全任务
                //没有会员卡号、手机号、昵称的卡券，需要再做补全
                if (string.IsNullOrEmpty(cvi.CardNo) || string.IsNullOrEmpty(cvi.Mobile) || string.IsNullOrEmpty(cvi.NickName))
                {
                    mctList.Add(new CouponUserComplementTask() { MallID = cvi.MallID, CVIID = cvi.ID });
                }
                #endregion
            }
            //新增券操作记录
            await coRepAsync.InsertBatchAsync(coList);
            //新增卡券用户信息补全任务
            if (mctList.Any())
            {
                await cuctRepAsync.AddBatch(mctList);
            }

            //将状态变更需要通知的券保存到 券状态变更通知任务表 中
            await TaskService.GetInstance.SaveCouponUseStateNotityTask(couponList, CouponChangeType.Use);
        }
        #endregion

        #endregion
    }
}
