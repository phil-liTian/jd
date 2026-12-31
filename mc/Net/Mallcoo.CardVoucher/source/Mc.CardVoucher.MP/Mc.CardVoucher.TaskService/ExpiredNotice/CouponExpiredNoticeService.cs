using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Basic;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Reflection;
using Mc.CardVoucher.MP.Repository.Keep;
using Mc.CardVoucher.Entity.Keep;
using Mc.Util;
using Mc.CardVoucher.MP.Business;

namespace Mc.CardVoucher.TaskService.ExpiredNotice
{
    /// <summary>
    /// 券过期通知相关业务系统Service
    /// </summary>
    public class CouponExpiredNoticeService
    {
        #region GetInstance
        private static readonly Lazy<CouponExpiredNoticeService> _lazy = new Lazy<CouponExpiredNoticeService>(() => { return new CouponExpiredNoticeService(); });
        public static CouponExpiredNoticeService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        #region RepositoryInit
        /// <summary>
        /// 券过期后通知相关业务系统任务 - 异步仓储
        /// </summary>
        private readonly CouponExpiredNoticeTaskRepositoryAsync centRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();

        ///// <summary>
        ///// 券过期后通知相关业务系统任务留存 - 异步仓储
        ///// </summary>
        //private readonly CouponExpiredNoticeTask_KeepRepositoryAsync centKeepRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTask_KeepRepositoryAsync>();

        /// <summary>
        /// 投放渠道 - 异步仓储
        /// </summary>
        private PutInChannelRepositoryAsync picRepAsync = RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();
        #endregion

        /// <summary>
        /// 任务重试次数
        /// </summary>
        private const int EXECUTE_COUNT = 2;
        /// <summary>
        /// 每批次获取的待执行任务条数
        /// </summary>
        private const int LIMIT = 200;

        //多线程配置
        readonly ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };

        /// <summary>
        /// 需要调用的业务系统集合
        /// </summary>
        private readonly static List<IExpiredNotice> callList = ObjectFactory.GetInsByInterface<IExpiredNotice>();

        #region 处理待执行任务

        public async Task Work()
        {
            for (int i = 0; i < 9999999; i++)
            {
                bool next = await WorkHandle();
                if (!next) { break; }
            }
        }

        /// <summary>
        /// 处理待执行任务
        /// </summary>
        /// <returns></returns>
        private async Task<bool> WorkHandle()
        {
            #region 获取待处理的任务
            var taskList = await centRepAsync.GetWait(EXECUTE_COUNT, LIMIT);
            if (taskList == null || taskList.Count == 0) { return false; }
            #endregion

            #region 获取所有可用的渠道信息
            var picList = await picRepAsync.GetList();
            #endregion

            #region 通知相关业务
            foreach (var task in taskList)
            {
                var pic = picList.FirstOrDefault(x => x.ID == task.PutInChannelID);
                if (pic == null)
                {
                    //任务无需再执行时，直接删除该任务
                    await centRepAsync.DeleteTask(task.ID);
                    continue;
                }

                #region 通知指定的所有业务系统
                Parallel.ForEach(callList, parallelOptions, call => { call.CallBusiness(task, pic).Wait(); });
                #endregion
                //完成任务
                await TaskOverHandle(task);
            }
            #endregion

            //是否还有下一批
            return (taskList.Count == LIMIT);
        }
        #endregion

        #region 任务执行完毕处理
        /// <summary>
        /// 任务执行完毕处理（所有相关业务系统都调用完毕后的任务处理）
        /// </summary>
        /// <param name="task"></param>
        private async Task TaskOverHandle(CouponExpiredNoticeTask task)
        {
            task.ExecuteCount += 1;
            task.UpdateTime = DateTime.Now;
            task.IsProcess = true;
            #region 查看所有业务系统调用结果，如果全部调用成功，则将该条任务执行状态置为完成
            if (task.RequestResult != null && task.RequestResult.Values != null)
            {
                foreach (var itemValue in task.RequestResult.Values)
                {
                    if (!itemValue)
                    {
                        task.IsProcess = false;
                        break;
                    }
                }
            }
            else
            {
                if (string.IsNullOrEmpty(task.Request))
                {
                    task.Request = "此过期券没有需要通知的业务系统";
                }
                if (string.IsNullOrEmpty(task.Response))
                {
                    task.Response = "此过期券没有需要通知的业务系统";
                }
            }
            #endregion
            if (task.IsProcess)
            {
                //任务无需再执行时，直接删除该任务
                await centRepAsync.DeleteTask(task.ID);
            }
            else
            {
                await centRepAsync.FinishTask(task);
            }
        }
        #endregion
    }
}
