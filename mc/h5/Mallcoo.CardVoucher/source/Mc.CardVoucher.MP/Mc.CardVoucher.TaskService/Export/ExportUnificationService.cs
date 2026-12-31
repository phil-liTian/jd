using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.TaskService.Redis;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Export
{
    /// <summary>
    /// 统一导出服务 Service
    /// </summary>
    public class ExportUnificationService
    {
        #region GetInstance
        private static Lazy<ExportUnificationService> _lazy = new Lazy<ExportUnificationService>(() => { return new ExportUnificationService(); });
        public static ExportUnificationService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ExportUnificationService() { }
        #endregion

        #region Repository Init
        /// <summary>
        /// 用户导出任务表仓储
        /// </summary>
        private UserExportTaskRepository ExportTaskRep
        {
            get { return RepositoryContainer.Resolve<UserExportTaskRepository>(); }
        }
        #endregion

        /// <summary>
        /// 需要调用的业务集合
        /// </summary>
        private readonly static List<IExportService> callList = ObjectFactory.GetInsByInterface<IExportService>();

        /// <summary>
        /// 每批次获取的任务量
        /// </summary>
        private const int LIMIT = 1;

        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_CARDVOUCHERINFOLISTSERVICE_NAME = "Export_CardVoucherInfoListService";
        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_MCCARDVOUCHERINFOLISTSERVICE_NAME = "Export_MCCardVoucherInfoListService";
        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_CARDVOUCHERPUTINCHANNELSERVICE_NAME = "Export_CardVoucherPutInChannelService";
        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_DELIVERYPOINTLISTSERVICE_NAME = "Export_DeliveryPointListService";
        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_MPPUTINCOUPONLISTSERVICE_NAME = "Export_MPPutInCouponListService";
        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_THIRDPARTYVCODESERVICE_NAME = "Export_ThirdPartyVCodeService";

        /// <summary>
        /// redis锁定key
        /// </summary>
        private const string KEY_EXPORT_COUPONDONATIONEXPORTSERVICE_NAME = "Export_CouponDonationExportService";

        #region 处理CardVoucherInfoListService任务
        /// <summary>
        /// 处理CardVoucherInfoListService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task CardVoucherInfoListServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_CARDVOUCHERINFOLISTSERVICE_NAME, 7200, CardVoucherInfoListServiceTask);
        }

        /// <summary>
        /// 处理CardVoucherInfoListService任务
        /// </summary>
        /// <returns></returns>
        private async Task CardVoucherInfoListServiceTask()
        {
            await HandleTask(ExportTaskType.CardVoucherInfoList);
        }

        /// <summary>
        /// 处理McCardVoucherInfoListService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task McCardVoucherInfoListServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_MCCARDVOUCHERINFOLISTSERVICE_NAME, 7200, McCardVoucherInfoListServiceTask);
        }

        /// <summary>
        /// 处理McCardVoucherInfoListService任务
        /// </summary>
        /// <returns></returns>
        private async Task McCardVoucherInfoListServiceTask()
        {
            await HandleTask(ExportTaskType.McCardVoucherInfoList);
        }
        #endregion

        #region 处理CardVoucherPutInChannelService任务
        /// <summary>
        /// 处理CardVoucherPutInChannelService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task CardVoucherPutInChannelServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_CARDVOUCHERPUTINCHANNELSERVICE_NAME, 7200, CardVoucherPutInChannelServiceTask);
        }
        /// <summary>
        /// 处理CardVoucherPutInChannelService任务
        /// </summary>
        /// <returns></returns>
        private async Task CardVoucherPutInChannelServiceTask()
        {
            await HandleTask(ExportTaskType.PutInChannelList);
        }
        #endregion

        #region 处理DeliveryPointListService任务
        /// <summary>
        /// 处理DeliveryPointListService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task DeliveryPointListServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_DELIVERYPOINTLISTSERVICE_NAME, 7200, DeliveryPointListServiceTask);
        }
        /// <summary>
        /// 处理DeliveryPointListService任务
        /// </summary>
        /// <returns></returns>
        private async Task DeliveryPointListServiceTask()
        {
            await HandleTask(ExportTaskType.DeliveryPointList);
        }
        #endregion

        #region 处理MPPutInCouponListService任务
        /// <summary>
        /// 处理MPPutInCouponListService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task MPPutInCouponListServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_MPPUTINCOUPONLISTSERVICE_NAME, 7200, MPPutInCouponListServiceTask);
        }
        /// <summary>
        /// 处理MPPutInCouponListService任务
        /// </summary>
        /// <returns></returns>
        private async Task MPPutInCouponListServiceTask()
        {
            await HandleTask(ExportTaskType.MPPutInCouponList);
        }
        #endregion

        #region 处理ThirdPartyVCodeService任务
        /// <summary>
        /// 处理ThirdPartyVCodeService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task ThirdPartyVCodeServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_THIRDPARTYVCODESERVICE_NAME, 7200, ThirdPartyVCodeServiceTask);
        }
        /// <summary>
        /// 处理ThirdPartyVCodeService任务
        /// </summary>
        /// <returns></returns>
        private async Task ThirdPartyVCodeServiceTask()
        {
            await HandleTask(ExportTaskType.ThirdPartyVCode);
        }
        #endregion

        #region 处理CouponDonationExportService任务
        /// <summary>
        /// 处理CouponDonationExportService任务-锁定
        /// </summary>
        /// <returns></returns>
        public async Task CouponDonationExportServiceTaskLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXPORT_COUPONDONATIONEXPORTSERVICE_NAME, 7200, CouponDonationExportServiceTask);
        }
        /// <summary>
        /// 处理CouponDonationExportService任务
        /// </summary>
        /// <returns></returns>
        private async Task CouponDonationExportServiceTask()
        {
            await HandleTask(ExportTaskType.CouponDonationList);
        }
        #endregion

        /// <summary>
        /// 处理任务
        /// </summary>
        /// <returns></returns>
        private async Task HandleTask(ExportTaskType exportTaskType)
        {
            //查询出排队中的记录导出任务
            var uetTaskList = await ExportTaskRep.GetWaitList(LIMIT, exportTaskType);
            if (uetTaskList == null || uetTaskList.Count == 0) { return; }

            foreach (var task in uetTaskList)
            {
                //调用对应业务去处理导出
                foreach (var call in callList)
                {
                    await call.Export(task);
                }
                //Parallel.ForEach(callList, parallelOptions, async call => { await call.Export(task); });
            }
        }
    }
}
