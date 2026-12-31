using Mc.Coupon.Weixin.Entity;
using Mc.Coupon.Weixin.Entity.Config;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Task.Repository;
using Mc.Coupon.Weixin.Task.Service.Redis;
using Mc.Coupon.Weixin.Task.Service.UseNotice.Notice;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Task.Service.UseNotice
{
    /// <summary>
    /// 券核销数据推送给第三方Task Service
    /// </summary>
    public class UseNoticeTaskService
    {
        #region GetInstance
        private static Lazy<UseNoticeTaskService> _lazy = new Lazy<UseNoticeTaskService>(() => { return new UseNoticeTaskService(); });
        public static UseNoticeTaskService GetInstance => _lazy.Value;
        private UseNoticeTaskService() { }
        #endregion

        /// <summary>
        /// 每批次获取数据量
        /// </summary>
        private const int LIMIT = 100;

        /// <summary>
        /// 任务最大执行次数
        /// </summary>
        private const int MAXCOUNT = 3;

        /// <summary>
        /// 当前的核销通知配置集合
        /// </summary>
        private List<UseNoticeConfig> useConfigList = new List<UseNoticeConfig>();

        /// <summary>
        /// 当前的核销通知配置 更新时间
        /// </summary>
        private DateTime useConfigUpdateTime;

        /// <summary>
        /// 动态创建实现类（TODO）
        /// 因为目前只有一个实现类，所以暂时没写此处的动态创建逻辑
        /// </summary>
        //private List<IUseNotice> useNoticeList = Fatctory.Create<IUseNotice>();
        private IUseNotice wecloudxNotice = new NoticeWecloudx();

        #region RepositoryInit
        /// <summary>
        /// 券核销结果通知三方配置仓储
        /// </summary>
        private readonly UseNoticeConfigRepoAsync useNoticeConfigRepo = RepositoryContainer.Resolve<UseNoticeConfigRepoAsync>();

        /// <summary>
        /// 券核销数据推送给第三方任务 仓储
        /// </summary>
        private readonly UseNoticeTaskRepoAsync useNoticeTaskRepo = RepositoryContainer.Resolve<UseNoticeTaskRepoAsync>();
        #endregion

        private const string KEY_NAME = "UseNoticeTaskService_Start";

        /// <summary>
        /// 启动任务执行
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task StartLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_NAME, 600, Start);
        }

        /// <summary>
        /// 启动任务执行
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task Start()
        {
            #region 获取一批待执行任务
            IEnumerable<UseNoticeTask> taskList = await useNoticeTaskRepo.GetBatchWating(LIMIT, MAXCOUNT);
            if (taskList.Count() == 0)
            {
                return;
            }
            #endregion

            //获取所有的核销通知配置（以确定要通知哪些第三方）
            List<UseNoticeConfig> configList = await GetAllUseConfig();

            foreach (var task in taskList)
            {
                //注：目前只有一个config
                foreach (var config in configList)
                {
                    bool result = await wecloudxNotice.Notice(config, task);
                    AddSuccessResult(task.SuccessResults, config.NoticeType, result);
                }

                //完成本次任务
                await Finish(task);
            }
        }

        #region 完成本次任务
        /// <summary>
        /// 完成本次任务
        /// </summary>
        /// <param name="task">任务</param>
        /// <returns></returns>
        private async System.Threading.Tasks.Task Finish(UseNoticeTask task)
        {
            #region 判断任务最终执行结果
            task.IsSuccess = true;
            foreach (var result in task.SuccessResults)
            {
                if (!result.NoticeResult)
                {
                    task.IsSuccess = false;
                    continue;
                }
            }
            #endregion
            task.IsLock = false;
            task.LockTime = DateTime.Now;
            task.Count++;

            await useNoticeTaskRepo.Finish(task);
        }
        #endregion

        /// <summary>
        /// 添加执行成功记录
        /// </summary>
        /// <param name="successResults"></param>
        /// <param name="noticeType"></param>
        /// <param name="noticeResult"></param>
        private void AddSuccessResult(List<SuccessResult> successResults, NoticeType noticeType, bool noticeResult)
        {
            var successResult = successResults.FirstOrDefault(x => x.NoticeType == noticeType);
            if (successResult == null)
            {
                successResult = new SuccessResult() { NoticeType = noticeType, NoticeResult = noticeResult };
                successResults.Add(successResult);
                return;
            }
            successResult.NoticeResult = noticeResult;
        }

        /// <summary>
        /// 获取所有的核销通知配置
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task<List<UseNoticeConfig>> GetAllUseConfig()
        {
            //每十分钟更新一次
            if (useConfigUpdateTime < DateTime.Now.AddMinutes(-10))
            {
                useConfigList = await useNoticeConfigRepo.GetAllConfig();
                useConfigUpdateTime = DateTime.Now;
            }

            return useConfigList;
        }
    }
}
