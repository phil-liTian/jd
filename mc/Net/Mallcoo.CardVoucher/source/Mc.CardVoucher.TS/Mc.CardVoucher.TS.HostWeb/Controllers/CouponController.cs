using Mc.CardVoucher.TS.Service;
using Mc.CardVoucher.TS.Service.ChangeCouponSync;
using Mc.CardVoucher.TS.Service.CouponUseState;
using Mc.CardVoucher.TS.Service.Expired;
using Mc.CardVoucher.TS.Service.ExpiredNotice;
using Mc.CardVoucher.TS.Service.TaskR;
using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.TS.HostWeb.Controllers
{
    /// <summary>
    /// 券信息处理 Controller
    /// </summary>
    [Route("Coupon/v1")]
    public class CouponController : BaseApiController
    {
        #region 发券接口后续流程处理任务
        /// <summary>
        /// 发券接口后续流程塞入Hangfire的周期性任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCoupon/SyncHangfire")]
        public async Task<JobResponse<string>> SendCouponSyncHangfire()
        {
            return await SendCouponService.GetInstance.SendCouponSyncHangfire();
        }

        /// <summary>
        /// 发券接口后续流程处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCoupon/FollowUp")]
        public async Task<JobResponse<string>> SendCouponFollowUp(JobRequestString request)
        {
            return await SendCouponService.GetInstance.SendCouponFollowUp(request);
        }
        #endregion

        #region 券变更接口后续流程压入hangfire的周期性任务（核销、口令核销、核销回滚、作废）
        /// <summary>
        /// 券变更接口后续流程压入hangfire的周期性任务（核销、口令核销、核销回滚、作废）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangeCoupon/SyncHangfire")]
        public async Task<JobResponse<string>> ChangeCouponSyncHangfire()
        {
            return await ChangeCouponSyncService.GetInstance.ChangeCouponSyncHangfire();
        }
        #endregion

        #region 核销接口后续步骤补全
        /// <summary>
        /// 核销接口后续步骤补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UseCoupon/FollowUp")]
        public async Task<JobResponse<string>> UseCouponFollowUp(JobRequestString request)
        {
            return await UseCouponService.GetInstance.UseCouponFollowUp(request);
        }
        #endregion

        //#region 券状态变更通知任务（用hangfire很麻烦，所以暂时在Task中开辟了两个任务来处理）
        ///// <summary>
        ///// 券状态变更通知任务写入hangfire
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("UseStateNotify/SyncHangfire")]
        //public async Task<JobResponse<string>> UseStateNotifySyncHangfire()
        //{
        //    return await UseStateNotifyService.GetInstance.ToHangfire();
        //}
        ///// <summary>
        ///// 券状态变更通知任务处理
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("UseStateNotify/Notify")]
        //public async Task<JobResponse<string>> UseStateNotify(JobRequestString request)
        //{
        //    return await UseStateNotifyService.GetInstance.Notify(request);
        //}
        //#endregion

        #region 废弃券（代码级别的废弃）
        /// <summary>
        /// 废弃券（代码级别的废弃）
        /// 猫酷券在发放时如果要求全部成功，则仅部分成功时，会将这部分成功的券物理删除，此处用来同步将es中的数据一起删除
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("AbandonedCoupon")]
        public async Task<JobResponse<string>> AbandonedCoupon()
        {
            return await SendAbandonedTaskService.GetInstance.AbandonedCoupon();
        }
        #endregion

        #region 券状态变更通知任务-发券（后台发券和IMS发券）
        /// <summary>
        /// 券状态变更通知任务-发券（后台发券和IMS发券）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UseState/NotifyReceiveLarge")]
        public async Task<JobResponse<string>> UseStateNotifyReceiveLarge()
        {
            return await UseStateNotifyTask.GetInstance.NotifyReceiveLarge();
        }
        #endregion

        #region 券状态变更通知任务-发券（其他业务渠道）
        /// <summary>
        /// 券状态变更通知任务-发券（其他业务渠道）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UseState/NotifyReceiveOther")]
        public async Task<JobResponse<string>> UseStateNotifyReceiveOther()
        {
            return await UseStateNotifyTask.GetInstance.NotifyReceiveOther();
        }
        #endregion

        #region 券状态变更通知任务-券过期
        /// <summary>
        /// 券状态变更通知任务-券过期
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UseState/NotifyExpire")]
        public async Task<JobResponse<string>> UseStateNotifyExpire()
        {
            return await UseStateNotifyTask.GetInstance.NotifyExpire();
        }
        #endregion

        #region 券状态变更通知任务-定制即时
        /// <summary>
        /// 券状态变更通知任务-定制即时
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UseState/NotifyCustom")]
        public async Task<JobResponse<string>> UseStateNotifyCustom()
        {
            return await CustomUseStateNotifyTask.GetInstance.NotifyCustom();
        }
        #endregion

        #region 券状态变更通知任务-快速
        /// <summary>
        /// 券状态变更通知任务-快速
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UseState/NotifyQuick")]
        public async Task<JobResponse<string>> UseStateNotifyQuick()
        {
            return await UseStateNotifyQuickTask.GetInstance.Notify();
        }
        #endregion


        #region 券过期后通知指定业务系统 任务
        /// <summary>
        /// 券过期后通知指定业务系统 任务
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("CouponExpired/Notice")]
        public async Task<JobResponse<string>> CouponExpiredNotice()
        {
            return await CouponExpiredNoticeService.GetInstance.Work();
        }
        #endregion

        #region 券自动过期 任务
        /// <summary>
        /// 券自动过期 任务（所有业务渠道）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Expire")]
        public async Task<JobResponse<string>> CouponExpire()
        {
            return await CouponExpiredTask.GetInstance.Expire();
        }

        /// <summary>
        /// 券自动过期 任务（普通业务渠道通道：非团购、非电商）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Expire/Common")]
        public async Task<JobResponse<string>> CouponExpireCommon()
        {
            return await CouponExpiredTask.GetInstance.Expire(false);
        }

        /// <summary>
        /// 券自动过期 任务（快速业务渠道通道：团购、电商）
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Expire/Fast")]
        public async Task<JobResponse<string>> CouponExpireFast()
        {
            return await CouponExpiredTask.GetInstance.Expire(true);
        }
        #endregion
    }
}