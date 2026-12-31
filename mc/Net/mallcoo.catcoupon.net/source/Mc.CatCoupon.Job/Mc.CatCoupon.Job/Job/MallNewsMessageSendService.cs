using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Job.Repository;
using Mc.CatCoupon.Util;
using Mc.MessageCenter.Protocol.Std;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.Job
{
    public class MallNewsMessageSendService
    {
        private static readonly Lazy<MallNewsMessageSendService> _lazy =
            new Lazy<MallNewsMessageSendService>(() => new MallNewsMessageSendService());

        private MallNewsMessageSendTaskRepositoryAsync mallRepAsync =
            GlobalAppContext.ServiceProvider.GetRequiredService<MallNewsMessageSendTaskRepositoryAsync>();

        private CatMallMiniAppConfigRepository miniAppConfigRepAsync =
            GlobalAppContext.ServiceProvider.GetRequiredService<CatMallMiniAppConfigRepository>();


        /// <summary>
        /// 每次获取条数
        /// </summary>
        const int _pageSize = 50;

        /// <summary>
        /// 重复执行次数
        /// </summary>
        const int _executeCount = 1;

        public static MallNewsMessageSendService GetInstance => _lazy.Value;

        private MallNewsMessageSendService()
        {
        }

        public async Task SendMessage()
        {
            //获取待处理任务集合
            var taskList = await mallRepAsync.GetWait(_executeCount, _pageSize);
            if (taskList == null || taskList.Count == 0) return;

            var taskListCopy = new List<MallNewsMessageSendTask>(taskList);
            var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = 10 };
            Parallel.ForEach(taskListCopy, parallelOptions, item => { SendTask(item).Wait(); });
        }

        /// <summary>
        /// 发券任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        private async Task SendTask(MallNewsMessageSendTask task)
        {
            try
            {
                //发送消息
                await SendMsg(task);
            }
            catch (Exception ex)
            {
                await GetOKModel(task, "报错", ex.ToString());
            }
        }

        #region 发送消息

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="item">当前任务实体</param>
        /// <returns></returns>
        private async Task SendMsg(MallNewsMessageSendTask item)
        {
            var request = new NewsMessage()
            {
                MallId = item.MallID,
                OpenId = item.OpenID,
                Title = item.Title,
                ThumbMediaID = item.ThumbMediaId,
                MiniProgramAppId = item.MiniProgrameAppId,
                MiniProgramPagepath = item.MiniProgramePagePath,
            };
            bool isNotProcess = await mallRepAsync.SetTaskProcessed(item.ID);
            if (isNotProcess)
            {
                try
                {
                    var msgResponse = Mc.MessageCenter.Client.Std.NewsMessageService.Instance.Send(request);
                    item.Response = Newtonsoft.Json.JsonConvert.SerializeObject(msgResponse);
                }
                catch (Exception ex)
                {
                    item.Response = ex.ToString();
                }

                item.UpdateTime = DateTime.Now;
                await mallRepAsync.FinishTask(item);
            }
        }

        #endregion

        /// <summary>
        /// 将任务结果置为完成
        /// </summary>
        /// <param name="item">任务实体</param>
        /// <param name="request">请求描述</param>
        /// <param name="response">返回描述</param>
        /// <returns></returns>
        private async Task GetOKModel(MallNewsMessageSendTask item, string request, string response)
        {
            item.IsProcess = true;
            item.Request = request;
            item.Response = response;
            item.UpdateTime = DateTime.Now;
            await mallRepAsync.FinishTask(item);
        }
    }
}