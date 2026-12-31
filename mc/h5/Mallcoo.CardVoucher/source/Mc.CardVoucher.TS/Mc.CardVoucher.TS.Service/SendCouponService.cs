using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.CouponCenter;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository.Coupon;
using Mc.CardVoucher.TS.Repository.CouponCenter;
using Mc.CardVoucher.TS.Repository.TaskR;
using Mc.CardVoucher.TS.Service.Expired;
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
    /// 发券相关service
    /// </summary>
    public class SendCouponService
    {
        #region GetInstance
        private static Lazy<SendCouponService> _lazy = new Lazy<SendCouponService>(() => { return new SendCouponService(); });
        public static SendCouponService GetInstance => _lazy.Value;
        private SendCouponService() { }
        #endregion

        #region Init
        /// <summary>
        /// 券信息 - 异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync couponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券生命周期-异步仓储
        /// </summary>
        private CouponLifeCycleRepositoryAsync coRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();

        /// <summary>
        /// 领取通知 任务-异步仓储
        /// </summary>
        private SendCouponNoticeTaskRepositoryAsync scntRepAsync => RepositoryContainer.Resolve<SendCouponNoticeTaskRepositoryAsync>();

        /// <summary>
        /// 发券接口后续流程补全任务 - 异步仓储
        /// </summary>
        private SendCouponFollowUpTaskRepositoryAsync scfutRepAsync => RepositoryContainer.Resolve<SendCouponFollowUpTaskRepositoryAsync>();

        /// <summary>
        /// 券即将过期时间记录表 仓储
        /// </summary>
        private CouponBeToExpireTimeRecordRepository beToExpireTimeRecordRepAsync => RepositoryContainer.Resolve<CouponBeToExpireTimeRecordRepository>();

        /// <summary>
        /// 券附属信息表 仓储
        /// </summary>
        private CouponAffiliateRepositoryAsync affiliateRepAsync => RepositoryContainer.Resolve<CouponAffiliateRepositoryAsync>();
        #endregion

        #region 发券接口后续流程塞入Hangfire的周期性任务
        /// <summary>
        /// 发券接口后续流程塞入Hangfire的周期性任务 每批次获取的任务数据条数
        /// </summary>
        private const int SEND_COUPON_SYNC_HANGFIRE_LIMIT = 500;

        /// <summary>
        /// 发券接口后续流程塞入Hangfire的周期性任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> SendCouponSyncHangfire()
        {
            #region 获取一批待执行的任务
            var taskList = await scfutRepAsync.GetWait(SEND_COUPON_SYNC_HANGFIRE_LIMIT);
            if (taskList == null || taskList.Count == 0) { return JobResponse.Ok(null, "暂无待处理任务"); }
            #endregion

            //将任务推入hangfire
            List<SendCouponFollowUpTask> successTaskList = SendToHangfire(taskList);

            #region 标记已处理的任务数据
            if (successTaskList.Count > 0)
            {
                await scfutRepAsync.PressIn(successTaskList.Select(x => x.ID));
            }
            #endregion

            return JobResponse.Ok(null, string.Format("任务处理完成，本次共处理{0}条", successTaskList.Count));
        }

        /// <summary>
        /// 将任务压入hangfire
        /// </summary>
        /// <param name="taskList">待处理任务集合</param>
        /// <returns></returns>
        private List<SendCouponFollowUpTask> SendToHangfire(List<SendCouponFollowUpTask> taskList)
        {
            //推入hangfire成功的任务集合
            List<SendCouponFollowUpTask> successTaskList = new List<SendCouponFollowUpTask>(taskList.Count);

            #region 将任务推入hangfire
            foreach (var task in taskList)
            {
                var result = StagingServiceFactory.Instance.Send(new StagingRequestString()
                {
                    AppID = Config.ServiceConfig.Hangfire_AppID_SendCouponFollowUpTask,
                    RouteUrl = Config.ServiceConfig.Hangfire_Route_SendCouponFollowUpTask,
                    Data = task.ID
                });
                if (result.IsSuccess)
                {
                    successTaskList.Add(task);
                }
            }
            #endregion

            return successTaskList;
        }

        #endregion

        #region 发券接口后续步骤补全
        /// <summary>
        /// 发券接口后续步骤补全
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JobResponse<string>> SendCouponFollowUp(JobRequestString request)
        {
            #region 获取对应任务数据
            var task = await scfutRepAsync.GetByLock(request.Data);
            if (task == null) { return await TaskExistsHandle(request.Data); }
            #endregion

            #region 获取对应批次的券集合数据
            List<CardVoucherInfo> couponList = await couponRepAsync.GetListByFollowUp(task.CouponIDList);
            if (couponList.Count == 0) { return JobResponse.Bad(request.Data, "未获取到对应券数据"); }
            #endregion

            #region 做发券接口后续流程补全
            //增加发券统计，创建券生命周期
            await SaveStatistics(couponList, task.ChangeChannel, task.ChangePlatform, task.ChangePeopleID, task.ChangePeople);
            //领券成功推送消息任务保存
            await SaveSendNoticeTask(couponList, task.ChangeChannel);
            //将状态变更需要通知的券保存到 券状态变更通知任务表 中
            await TaskService.GetInstance.SaveCouponUseStateNotityTask(couponList, CouponChangeType.Receive);
            #endregion

            //保存券即将过期时间记录
            await SaveBeToExpireTimeRecord(couponList);

            //如果发放就过期的券，则直接按照已过期券处理
            await CouponExpireFollowHandle(task, couponList);


            #region 完成任务
            await scfutRepAsync.Finish(task.ID);
            #endregion

            //返回任务执行成功结果
            return JobResponse.Ok(task.ID, string.Format("任务执行成功，共处理{0}条券数据", couponList.Count));
        }

        /// <summary>
        /// 发券已过期的后续流程处理
        /// </summary>
        /// <param name="task"></param>
        /// <param name="couponList"></param>
        /// <returns></returns>
        private static async Task CouponExpireFollowHandle(SendCouponFollowUpTask task, List<CardVoucherInfo> couponList)
        {
            //注：此种情况下，已过期服务不会再处理该券的过期后续流程，所以需要在此处手动处理
            List<CardVoucherInfo> couponExpireList = couponList.Where(x => x.UseState == UseCouponState.Expire && x.OverdueTime <= task.CreateTime).ToList();
            if (couponExpireList.Count == 0)
            {
                return;
            }

            await CouponExpiredTask.GetInstance.CouponExpireFollowHandle(couponExpireList);
        }

        #region 没有锁定到的任务返回结果处理
        /// <summary>
        /// 没有锁定到的任务返回结果处理
        /// </summary>
        /// <param name="taskID">任务ID</param>
        /// <returns></returns>
        private async Task<JobResponse<string>> TaskExistsHandle(string taskID)
        {
            bool taskExists = await scfutRepAsync.ExistsByID(taskID);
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

        #region 增加发券统计，创建券生命周期
        /// <summary>
        /// 增加发券统计，创建券生命周期
        /// </summary>
        /// <param name="couponList">发成功的券集合</param>
        /// <param name="changeChannel">发券渠道</param>
        /// <param name="changePlatform">发券平台</param>
        /// <param name="changePeopleID">发券用户ID</param>
        /// <param name="changePeople">发券用户名</param>
        /// <returns></returns>
        private async Task SaveStatistics(List<CardVoucherInfo> couponList, CouponChangeChannelV2 changeChannel, CouponChangePlatformV2 changePlatform
            , long changePeopleID, string changePeople)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            var coList = new List<CouponLifeCycle>();
            foreach (var coupon in couponList)
            {
                #region 发券统计（如果有发券方则需要统计）
                await StatisticsService.GetInstance.SendStatistics(coupon.MallID, coupon.SendShopID, coupon.CouponCenterRuleID, coupon.SendType);
                #endregion

                #region 创建券生命周期
                CouponLifeCycle co = new CouponLifeCycle();
                co.CardVoucherInfoID = coupon.ID;
                co.CardVoucherRuleID = coupon.CouponCenterRuleID;
                co.ChangeChannel = changeChannel;
                co.ChangePeople = changePeople;
                co.UserID = coupon.UserID;
                co.ChangePeopleID = changePeopleID;
                co.ChangePlatform = changePlatform;
                co.ChangeTime = coupon.CreateTime;
                co.ChangeType = CouponChangeType.Receive;
                co.MallID = co.OperatMallID = coupon.MallID;
                co.GroupID = coupon.GroupID;
                #region 发券方记录（如果有的话）
                co.OperationType = coupon.SendType;
                co.ShopID = coupon.SendShopID;
                #endregion
                coList.Add(co);
                #endregion
            }
            //新增券操作记录
            await coRepAsync.AddList(coList);
        }
        #endregion

        #region 领券成功推送消息任务保存
        /// <summary>
        /// 领券成功推送消息任务保存
        /// </summary>
        /// <param name="cviList">发放成功的券列表</param>
        /// <param name="changeChannel">发券渠道</param>
        /// <returns></returns>
        private async Task SaveSendNoticeTask(List<CardVoucherInfo> couponList, CouponChangeChannelV2 changeChannel)
        {
            if (couponList == null || couponList.Count == 0) { return; }

            //同一次发券接口中的MallID肯定是同一个
            long mallID = couponList.First().MallID;

            var couponDic = couponList.GroupBy(x => x.UserID).ToDictionary(x => x.Key);
            List<SendCouponNoticeTask> sendTaskList = new List<SendCouponNoticeTask>();
            foreach (var dicKey in couponDic.Keys)
            {
                SendCouponNoticeTask model = new SendCouponNoticeTask()
                {
                    UserID = dicKey,
                    MallID = mallID,
                    ChangeChannel = changeChannel
                };
                model.CVIList = couponDic[dicKey].Select(x => x.ID).ToList();
                sendTaskList.Add(model);
            }

            await scntRepAsync.AddBatch(sendTaskList);
        }
        #endregion

        #region 保存券即将过期时间记录
        /// <summary>
        /// 保存券即将过期时间记录
        /// </summary>
        /// <param name="couponList"></param>
        /// <returns></returns>
        private async Task SaveBeToExpireTimeRecord(List<CardVoucherInfo> couponList)
        {
            IEnumerable<long> couponIDs = couponList.Where(x => x.IsExpireMsg).Select(x => x.ID);
            if (couponIDs.Count() == 0) { return; }

            List<CouponAffiliate> affiliateList = await affiliateRepAsync.GetListForBeToExpireRecord(couponIDs);

            List<CouponBeToExpireTimeRecord> btetRecordList = new List<CouponBeToExpireTimeRecord>(couponList.Count);
            foreach (CardVoucherInfo coupon in couponList)
            {
                CouponAffiliate affiliate = affiliateList.FirstOrDefault(x => x.CouponID == coupon.ID);
                if (affiliate == null) { continue; }

                //获取券过期推送通知的时间配置
                MsgTime expireMsgTime = GetExpireMsgTime(affiliate.ExpireMsgTime);

                //发送时间
                DateTime sendTime = coupon.OverdueTime.AddDays(-expireMsgTime.Ahead).Date.Add(expireMsgTime.NoticeTime);
                //如果已经过了发送时间，则不需要再去推送
                if (sendTime <= DateTime.Now) { continue; }

                CouponBeToExpireTimeRecord btetRecord = new CouponBeToExpireTimeRecord()
                {
                    CouponID = coupon.ID,
                    MallID = coupon.MallID,
                    UserID = coupon.UserID,
                    SendTime = sendTime,
                    CreateTime = DateTime.Now
                };
                btetRecordList.Add(btetRecord);
            }

            if (btetRecordList.Count > 0)
            {
                await beToExpireTimeRecordRepAsync.AddBatch(btetRecordList);
            }
        }

        /// <summary>
        /// 获取券过期推送通知的时间配置
        /// </summary>
        /// <param name="expireMsgTime"></param>
        /// <returns></returns>
        private MsgTime GetExpireMsgTime(MsgTime expireMsgTime)
        {
            if (expireMsgTime != null && expireMsgTime.NoticeTime != null)
            {
                return expireMsgTime;
            }

            //没有配置通知时间的，则统一按照老逻辑，在固定提前1天的10点通知
            return new MsgTime()
            {
                Ahead = 1,
                NoticeTime = new TimeSpan(10, 00, 00)
            };
        }
        #endregion

        #endregion
    }
}
