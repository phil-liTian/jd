using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Task.Repository;
using Mc.Coupon.Weixin.Util;
using System;
using System.Configuration;
using Mc.Util;
using Newtonsoft.Json;
using Mc.Coupon.Weixin.Task.MQService.MQ;
using Mc.Coupon.Weixin.Task.Service.Redis;

namespace Mc.Coupon.Weixin.Task.Service.Coupon
{
    public class CouponUseDetailService
    {
        #region 仓储
        private static ErrorLogRepoAsync errorLogRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepoAsync>();
            }
        }
        private static DownloadTaskRepoAsync downloadRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<DownloadTaskRepoAsync>();
            }
        }
        private static CouponUseDetailRepoAsync couponUseRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CouponUseDetailRepoAsync>();
            }
        }
        #endregion

        private const string KEY_EXCUTECOUPONUSE_NAME = "CouponUseDetailService_ExcuteCouponUse";

        /// <summary>
        /// 券明细通知清结算中心 加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ExcuteCouponUseLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXCUTECOUPONUSE_NAME, 600, ExcuteCouponUse);
        }

        /// <summary>
        /// 券明细通知清结算中心
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ExcuteCouponUse()
        {
            //获取所有已下载完毕的任务记录
            var dowlloaded = await downloadRepo.GetDownloadedAsync();
            if (dowlloaded.Count <= 0)
            {
                return;
            }
            foreach (var id in dowlloaded)
            {
                //获取一个已下载完毕数据待处理的下载任务
                var task = await downloadRepo.GetOneAndUpdateDataStatus(id);
                if (task == null)
                {
                    break;
                }
                //是否全部入队成功
                var isAllOK = true;
                //查找到对应这个批次的所有未处理的明细数据
                var list = await couponUseRepo.GetListByStockId(task.StockId);
                if (list.Count > 0)
                {
                    //循环插入队列
                    foreach (var detail in list)
                    {
                        if (await CouponSettlementPublish(detail))
                        {
                            //入队成功更新状态
                            await couponUseRepo.UpdateExcuteStatus(detail.ID, ExecuteStatus.ExecuteSuccess);
                        }
                        else
                        {
                            isAllOK = false;
                        }
                    }
                }
                if (isAllOK)
                {
                    //数据全部处理完成
                    await downloadRepo.UpdateDataStatus(task.ID, DownloadDataStatus.Done);
                }
                else
                {
                    //有失败的数据还原初始状态
                    await downloadRepo.UpdateDataStatus(task.ID, DownloadDataStatus.None);
                }

            }
        }

        /// <summary>
        /// 券核销通知清结算中心
        /// </summary>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task<bool> CouponSettlementPublish(CouponUseDetail detail)
        {
            try
            {
                var useType = Mc.Settlement.Enum.UseType.Use;
                if (detail.TransactionType == CouponTransactionType.Refund)
                    useType = Mc.Settlement.Enum.UseType.Cancle;

                //通知清结算中心（队列）
                return CouponSettlementMQ.GetInstance.Send(new MQService.Model.CouponSettlementDetail
                {
                    MallID = detail.MallID,
                    Amount = detail.CouponAmount,
                    CashBusinessID = 1,
                    CashPlatformID = 1,
                    UseType = useType,
                    OneBusRefID = detail.StockId,
                    TwoBusRefID = detail.CouponId,
                    RefID = detail.RefID,
                    OneBusRefNO = detail.TransactionId,
                    OptionTime = detail.TransactionTime,
                    ISPNO = System.Configuration.ConfigurationManager.AppSettings["ServerMchid"]
                });
            }
            catch (Exception ex)
            {
                await errorLogRepo.InsertExceptionLogAsync("CouponBusiness.CouponSettlementPublish", "券使用明细通知清结算中心入队失败", ex, JsonConvert.SerializeObject(detail));
                return false;
            }
        }
    }
}